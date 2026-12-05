using dnSpy.MCP.Domain.Documents;
using System.Reflection;

namespace dnSpy.MCP.Scripting.Metadata {
    /** Builds the scripting API catalog by reflecting over IDnSpyContext and ScriptApiAttribute. */
    public static class ScriptApiCatalogBuilder {
        private static readonly Assembly ScriptingAssembly = typeof(IDnSpyContext).Assembly;
        private static readonly Assembly DomainAssembly = typeof(DocumentSummary).Assembly;

        /**
         * Builds all catalog entries rooted at the specified global context identifier.
         * @param rootName Global script variable name, typically "ctx".
         * @return Sorted API entries including related DTO schemas.
         */
        public static ScriptApiEntry[] Build(string rootName = "ctx") {
            if (string.IsNullOrWhiteSpace(rootName)) {
                throw new ArgumentException("Root name cannot be null or whitespace.", nameof(rootName));
            }

            var entries = new List<ScriptApiEntry>();
            var rootType = typeof(IDnSpyContext);
            var rootAttribute = RequireAttribute(rootType, rootName);

            entries.Add(CreateEntry(
                name: rootName,
                signature: $"{FormatTypeName(rootType)} {rootName}",
                attribute: rootAttribute,
                relatedTypes: Array.Empty<ScriptDtoSchema>()));

            ScanInterface(rootType, rootName, entries);
            return entries
                .OrderBy(entry => entry.Name, StringComparer.Ordinal)
                .ToArray();
        }

        /** Recursively scans public properties and methods of a scripting API interface. */
        private static void ScanInterface(Type interfaceType, string prefix, List<ScriptApiEntry> entries) {
            // Sort reflected members because reflection order is not guaranteed across runtimes.
            var properties = interfaceType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .OrderBy(prop => prop.Name, StringComparer.Ordinal);

            foreach (var prop in properties) {
                var fullName = $"{prefix}.{prop.Name}";
                var attribute = RequireAttribute(prop, fullName);
                var propType = prop.PropertyType;

                entries.Add(CreateEntry(
                    name: fullName,
                    signature: $"{FormatTypeName(propType)} {prop.Name} {{ get; }}",
                    attribute: attribute,
                    relatedTypes: CollectDtos(new[] { propType })));

                // Recurse only into sub-API interfaces defined in this assembly (never into BCL interfaces).
                if(propType.Assembly == ScriptingAssembly && propType.IsInterface) {
                    ScanInterface(propType, fullName, entries);
                }
            }

            // Exclude special-name methods (e.g. compiler-generated property getters like get_Documents).
            var methods = interfaceType
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(method => !method.IsSpecialName)
                .OrderBy(method => method.Name, StringComparer.Ordinal);

            foreach (var method in methods) {
                var fullName = $"{prefix}.{method.Name}";
                var attribute = RequireAttribute(method, fullName);
                var parameters = method.GetParameters();

                // Collect DTO schemas from both parameter types (options) and return type (results).
                var paramTypes = parameters.Select(p => p.ParameterType);
                var candidateType = paramTypes.Append(method.ReturnType);

                entries.Add(CreateEntry(
                    name: fullName,
                    signature: FormatMethodSignature(method, parameters),
                    attribute: attribute,
                    relatedTypes: CollectDtos(candidateType)));
            }
        }

        /** Gets the required ScriptApiAttribute or throws if missing. */
        private static ScriptApiAttribute RequireAttribute(MemberInfo member, string apiName) {
            return member.GetCustomAttribute<ScriptApiAttribute>()
                ?? throw new InvalidOperationException(
                    $"Missing [ScriptApi] attribute on '{apiName}' ({member.DeclaringType?.Name ?? member.Name}).");
        }

        /** Creates a ScriptApiEntry from reflected metadata and attribute fields. */
        private static ScriptApiEntry CreateEntry(
            string name,
            string signature,
            ScriptApiAttribute attribute,
            ScriptDtoSchema[] relatedTypes) {
            return new ScriptApiEntry(
                Name: name,
                Category: attribute.Category,
                Signature: signature,
                Description: attribute.Description,
                Returns: attribute.Returns ?? string.Empty,
                Notes: attribute.Notes ?? string.Empty,
                Example: attribute.Example ?? string.Empty,
                RelatedTypes: relatedTypes);
        }

        /** Formats a method into a C#-style signature string. */
        private static string FormatMethodSignature(MethodInfo method, ParameterInfo[] parameters) {
            var formattedParameters = parameters.Select(FormatParameter);
            return $"{FormatTypeName(method.ReturnType)} {method.Name}({string.Join(", ", formattedParameters)})";
        }

        /** Collects schemas for all custom DTO types reachable from seedTypes via BFS. */
        private static ScriptDtoSchema[] CollectDtos(IEnumerable<Type> seedTypes) {
            var queue = new Queue<Type>();
            var visited = new HashSet<Type>();
            var dtoSchemas = new List<ScriptDtoSchema>();

            foreach (var seed in seedTypes) {
                EnqueueDtoCandidates(seed, queue);
            }

            while (queue.Count > 0) { 
                var current = queue.Dequeue();
                // Cycle guard: prevents duplicate entries and infinite loops on self-referencing DTOs.
                if (!visited.Add(current)) continue;

                var fields = current
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(prop => {
                        // Enqueue nested DTO types referenced by this property.
                        EnqueueDtoCandidates(prop.PropertyType, queue);
                        return new ScriptFieldSchema(prop.Name, FormatTypeName(prop.PropertyType));
                    })
                    .ToArray();

                dtoSchemas.Add(new ScriptDtoSchema(FormatTypeName(current), fields));
            }
            return dtoSchemas.OrderBy(s => s.TypeName, StringComparer.Ordinal).ToArray();
        }

        /** Unwraps arrays, nullables, and generics, enqueuing concrete DTO classes from this assembly. */
        private static void EnqueueDtoCandidates(Type type, Queue<Type> queue) {
            if(type.IsArray && type.GetElementType() is Type elementType) {
                EnqueueDtoCandidates(elementType, queue);
                return;
            }
            if(Nullable.GetUnderlyingType(type) is Type underlyingType) {
                EnqueueDtoCandidates(underlyingType, queue);
                return;
            }
            if (type.IsGenericType) {
                // Inspect generic type arguments; do not return early in case the wrapper itself is a DTO.
                foreach (var arg in type.GetGenericArguments()) {
                    EnqueueDtoCandidates(arg, queue);                    
                }
            }
            // Only accept concrete DTO classes owned by this assembly (filters out BCL types and interfaces).
            if ((type.Assembly == DomainAssembly || type.Assembly == ScriptingAssembly)
                && type.IsClass && !type.IsAbstract && !type.IsInterface) {
                queue.Enqueue(type);
            }
        }

        /** Formats a single method parameter, including its default value if present. */
        private static string FormatParameter(ParameterInfo parameter) {
            var name = parameter.Name ?? "arg";
            var text = $"{FormatTypeName(parameter.ParameterType)} {name}";
            if(parameter.HasDefaultValue) {
                text += $" = {FormatDefaultValue(parameter.DefaultValue)}";
            }
            return text;
        }

        /** Formats a parameter default value as a C# literal. */
        private static string FormatDefaultValue(object? value) => value switch {
            null => "null",
            // bool.ToString() returns "True"/"False", so map to lowercase C# literals.
            bool flag => flag ? "true" : "false",
            string text => $"\"{text.Replace("\\","\\\\").Replace("\"","\\\"")}\"",
            uint number => $"{number}u",
            long number => $"{number}L",
            _=> value.ToString() ?? "default"
        };

        /** Formats a Type using concise C# syntax. */
        private static string FormatTypeName(Type type) {
            if (type == typeof(void)) return "void";
            if (type == typeof(string)) return "string";
            if (type == typeof(bool)) return "bool";
            if (type == typeof(int)) return "int";
            if (type == typeof(uint)) return "uint";
            if (type == typeof(long)) return "long";
            if (type == typeof(ulong)) return "ulong";
            if (type == typeof(object)) return "object";

            if (type.IsArray && type.GetElementType() is Type elementType) {
                return FormatTypeName(elementType) + "[]";
            }

            if (Nullable.GetUnderlyingType(type) is Type underlyingType) {
                return FormatTypeName(underlyingType) + "?";
            }

            if (type.IsGenericType) {
                // Strip the reflection generic arity suffix (e.g. "List`1" -> "List") using Substring for netstandard2.0.
                var tickIndex = type.Name.IndexOf('`');
                var baseName = tickIndex >= 0 ? type.Name.Substring(0, tickIndex) : type.Name;
                var args = string.Join(", ", type.GetGenericArguments().Select(FormatTypeName));
                return $"{baseName}<{args}>";
            }
            return type.Name;
        }
    }
}
