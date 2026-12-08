using System;
using System.Collections.Generic;

namespace ET
{
    public static class LSInputCommandRegistry
    {
        [StaticField]
        private static readonly Dictionary<LSCommandType, ILSInputCommand> CommandsLazy ;

        static LSInputCommandRegistry()
        {
            CommandsLazy = BuildCommands();
        }

        public static bool TryGet(LSCommandType commandType, out ILSInputCommand command)
        {
            return CommandsLazy.TryGetValue(commandType, out command);
        }

        private static Dictionary<LSCommandType, ILSInputCommand> BuildCommands()
        {
            Dictionary<LSCommandType, ILSInputCommand> commands = new();

            foreach (Type type in CodeTypes.Instance.GetTypes(typeof (LSInputCommandAttribute)))
            {
                if (type.ContainsGenericParameters)
                {
                    Log.Error($"LSInputCommand {type.Name} 不能是未封闭的泛型类型");
                    continue;
                }

                if (Activator.CreateInstance(type) is not ILSInputCommand command)
                {
                    Log.Error($"LSInputCommand {type.Name} 需要继承 ILSInputCommand");
                    continue;
                }

                foreach (object attr in type.GetCustomAttributes(typeof (LSInputCommandAttribute), false))
                {
                    if (attr is LSInputCommandAttribute commandAttribute)
                    {
                        commands[commandAttribute.Type] = command;
                    }
                }
            }

            return commands;
        }
    }
}