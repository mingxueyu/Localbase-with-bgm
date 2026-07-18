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
            var sb = new StringBuilder();
            sb.AppendLine("// Auto-generated constants from C# enums");
            sb.AppendLine();

            foreach (var type in types.Where(t => t.IsEnum).OrderBy(t => t.FullName))
            {
                sb.AppendLine($"// {type.FullName}");
                foreach (var name in Enum.GetNames(type))
                {
                    var value = Convert.ToInt32(Enum.Parse(type, name));
                    sb.AppendLine($"export const {type.Name}_{name} = {value};");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
