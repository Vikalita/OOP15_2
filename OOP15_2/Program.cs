using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15_2
{
    public interface ISwitchable
    {
        void On();
        void Off();
    }
    public interface ILevel
    {
        void SetLevel(int level);
    }
    class Lamp : ISwitchable, ILevel
    {
        private int level = 0; 
        bool isOn = false;
        public void On()
        {
            isOn = true;
            level = 100; 
            Console.WriteLine("Лампа включена. Уровень: 100");
        }
        public void Off()
        {
            isOn = false;
            level = 0; 
            Console.WriteLine("Лампа выключена. Уровень: 0");
        }
        public void SetLevel(int level)
        {
            if (level < 0) level = 0;
            if (level > 100) level = 100;
            this.level = level;
            Console.WriteLine($"Уровень лампы установлен на: {level}");
        }
        class Fan : ISwitchable
        {
            private bool isOn = false;
            public void On()
            {
                isOn = true;
                Console.WriteLine("Вентилятор включен");
            }
            public void Off()
            {
                isOn = false;
                Console.WriteLine("Вентилятор выключен");
            }
            internal class Program
            {
                static void Main(string[] args)
                {
                    var devices = new List<object> { new Lamp(), new Fan() };
                    foreach (var device in devices)
                    {
                        if (device is ISwitchable switch1)
                        {
                            switch1.On();
                            if (device is ILevel level)
                            {
                                level.SetLevel(50); 
                            }
                            switch1.Off();
                        }
                    }
                }
            }
        }
    }
}
