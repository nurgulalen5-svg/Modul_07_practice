using System;
using System.Collections.Generic;

namespace DesignPatternsModule07
{
    interface ICommand
    {
        void Execute();
        void Undo();
    }

    // устройства
    class Light
    {
        public void On() => Console.WriteLine("свет включен");
        public void Off() => Console.WriteLine("свет выключен");
    }

    class TV
    {
        public void On() => Console.WriteLine("телевизор включен");
        public void Off() => Console.WriteLine("телевизор выключен");
    }

    class AC
    {
        public void On() => Console.WriteLine("кондиционер включен");
        public void Off() => Console.WriteLine("кондиционер выключен");
    }

    class LightOnCommand : ICommand
    {
        Light light;
        public LightOnCommand(Light l) { light = l; }
        public void Execute() => light.On();
        public void Undo() => light.Off();
    }

    class LightOffCommand : ICommand
    {
        Light light;
        public LightOffCommand(Light l) { light = l; }
        public void Execute() => light.Off();
        public void Undo() => light.On();
    }

    class TVOnCommand : ICommand
    {
        TV tv;
        public TVOnCommand(TV t) { tv = t; }
        public void Execute() => tv.On();
        public void Undo() => tv.Off();
    }

    class TVOffCommand : ICommand
    {
        TV tv;
        public TVOffCommand(TV t) { tv = t; }
        public void Execute() => tv.Off();
        public void Undo() => tv.On();
    }

    class ACOnCommand : ICommand
    {
        AC ac;
        public ACOnCommand(AC a) { ac = a; }
        public void Execute() => ac.On();
        public void Undo() => ac.Off();
    }

    class ACOffCommand : ICommand
    {
        AC ac;
        public ACOffCommand(AC a) { ac = a; }
        public void Execute() => ac.Off();
        public void Undo() => ac.On();
    }

    // Макрокоманда
    class MacroCommand : ICommand
    {
        List<ICommand> commands;
        public MacroCommand(List<ICommand> cmds) { commands = cmds; }
        public void Execute()
        {
            foreach (var cmd in commands)
                cmd.Execute();
        }
        public void Undo()
        {
            for (int i = commands.Count - 1; i >= 0; i--)
                commands[i].Undo();
        }
    }

    class RemoteControl
    {
        ICommand lastCommand;
        public void PressButton(ICommand command)
        {
            command.Execute();
            lastCommand = command;
        }

        public void PressUndo()
        {
            if (lastCommand != null)
                lastCommand.Undo();
        }
    }


    abstract class ReportGenerator
    {
        public void GenerateReport()
        {
            CollectData();
            FormatData();
            AddHeader();
            if (CustomerWantsSave())
                SaveReport();
            Console.WriteLine("Отчет готов\n");
        }

        public abstract void CollectData();
        public abstract void FormatData();
        public abstract void AddHeader();
        public abstract void SaveReport();

        public virtual bool CustomerWantsSave() => true;
    }

    class PdfReport : ReportGenerator
    {
        public override void CollectData() => Console.WriteLine("собираем данные для PDF");
        public override void FormatData() => Console.WriteLine("форматируем PDF данные");
        public override void AddHeader() => Console.WriteLine("добавляем заголовок PDF");
        public override void SaveReport() => Console.WriteLine("сохраняем PDF отчет");
    }

    class ExcelReport : ReportGenerator
    {
        public override void CollectData() => Console.WriteLine("собираем данные для Excel");
        public override void FormatData() => Console.WriteLine("форматируем Excel данные");
        public override void AddHeader() => Console.WriteLine("добавляем заголовок Excel");
        public override void SaveReport() => Console.WriteLine("сохраняем Excel отчет");
    }

    class HtmlReport : ReportGenerator
    {
        public override void CollectData() => Console.WriteLine("собираем данные для HTML");
        public override void FormatData() => Console.WriteLine("форматируем HTML данные");
        public override void AddHeader() => Console.WriteLine("добавляем заголовок HTML");
        public override void SaveReport() => Console.WriteLine("сохраняем HTML отчет");
    }

    interface IMediator
    {
        void SendMessage(string message, IUser user, string channel = "default");
        void AddUser(IUser user, string channel = "default");
    }

    interface IUser
    {
        string Name { get; }
        void Receive(string message, string channel);
    }

    class User : IUser
    {
        public string Name { get; private set; }
        IMediator mediator;
        public User(string name, IMediator med) { Name = name; mediator = med; }

        public void Send(string message, string channel = "default")
        {
            Console.WriteLine($"{Name} отправляет сообщение: {message}");
            mediator.SendMessage(message, this, channel);
        }

        public void Receive(string message, string channel)
        {
            Console.WriteLine($"{Name} получил в {channel}: {message}");
        }
    }

    class ChatMediator : IMediator
    {
        Dictionary<string, List<IUser>> channels = new Dictionary<string, List<IUser>>();

        public void AddUser(IUser user, string channel = "default")
        {
            if (!channels.ContainsKey(channel))
                channels[channel] = new List<IUser>();
            channels[channel].Add(user);
            Console.WriteLine($"{user.Name} присоединился к каналу {channel}");
        }

        public void SendMessage(string message, IUser user, string channel = "default")
        {
            if (!channels.ContainsKey(channel))
            {
                Console.WriteLine($"канал {channel} не существует!");
                return;
            }
            foreach (var u in channels[channel])
            {
                if (u != user)
                    u.Receive(message, channel);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Команды");
            Light light = new Light();
            TV tv = new TV();
            AC ac = new AC();

            RemoteControl remote = new RemoteControl();

            remote.PressButton(new LightOnCommand(light));
            remote.PressButton(new TVOnCommand(tv));
            remote.PressUndo(); 
            remote.PressButton(new ACOnCommand(ac));

            List<ICommand> party = new List<ICommand>()
            {
                new LightOnCommand(light),
                new TVOnCommand(tv),
                new ACOnCommand(ac)
            };
            MacroCommand partyMode = new MacroCommand(party);
            remote.PressButton(partyMode);
            remote.PressUndo(); 

            Console.WriteLine("Пример");
            ReportGenerator pdf = new PdfReport();
            ReportGenerator excel = new ExcelReport();
            ReportGenerator html = new HtmlReport();

            pdf.GenerateReport();
            excel.GenerateReport();
            html.GenerateReport();

            Console.WriteLine("Медиатор");
            ChatMediator chat = new ChatMediator();
            User alice = new User("Aлия", chat);
            User bob = new User("Нургуль", chat);
            User charlie = new User("Руслан", chat);

            chat.AddUser(alice, "general");
            chat.AddUser(bob, "general");
            chat.AddUser(charlie, "gaming");

            alice.Send("Привет всем!", "general");
            bob.Send("Привет, Алия!", "general");
            charlie.Send("Привет из игрового канала!", "gaming");
        }
    }
}
