using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Bootstrap.Components.Miscellaneous
{
    public static class ConstantsGenerator
    {
        public static string Generate(List<Type> types)
        {
            var nl = Environment.NewLine;
            var sb = new StringBuilder();
            sb.Append("// AUTO-GENERATED FROM server enums. Do not edit manually.").Append(nl);
            sb.Append("/* eslint-disable */").Append(nl);

            foreach (var type in types.Where(t => t.IsEnum))
            {
                var name = type.Name;
                var members = Enum.GetNames(type)
                    .Select(n => (Name: n, Value: Convert.ToInt64(Enum.Parse(type, n))))
                    .ToList();

                // export enum X { A = 0, ... }
                sb.Append(nl);
                sb.Append($"export enum {name} {{").Append(nl);
                sb.Append(string.Join("," + nl, members.Select(m => $"  {m.Name} = {m.Value}"))).Append(nl);
                sb.Append('}').Append(nl);

                // export const xs = [ { label: 'A', value: X.A }, ... ] as const;
                sb.Append(nl);
                sb.Append($"export const {Pluralize(name)} = [").Append(nl);
                sb.Append(string.Join("," + nl,
                    members.Select(m => $"  {{ label: '{m.Name}', value: {name}.{m.Name} }}"))).Append(nl);
                sb.Append("] as const;").Append(nl);

                // export const XLabel: Record<X, string> = { [X.A]: 'A', ... };
                sb.Append(nl);
                sb.Append($"export const {name}Label: Record<{name}, string> = {{").Append(nl);
                sb.Append(string.Join("," + nl,
                    members.Select(m => $"  [{name}.{m.Name}]: '{m.Name}'"))).Append(nl);
                sb.Append("};").Append(nl);
            }

            return sb.ToString().TrimEnd('\r', '\n');
        }

        private static string Pluralize(string typeName)
        {
            var camel = char.ToLowerInvariant(typeName[0]) + typeName.Substring(1);
            if (camel.EndsWith("us"))
            {
                return camel + "es";
            }

            if (camel.EndsWith("s"))
            {
                return camel;
            }

            if (camel.Length > 1 && camel.EndsWith("y") && !"aeiou".Contains(camel[camel.Length - 2]))
            {
                return camel.Substring(0, camel.Length - 1) + "ies";
            }

            return camel + "s";
        }
    }
}
