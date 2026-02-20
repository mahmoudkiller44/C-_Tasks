using System;

namespace Task8_ButtonEvents
{
    public delegate void ClickHandler(object sender, string buttonName);

    class Button
    {
        public string Name { get; set; }
        public event ClickHandler Click;

        public Button(string name)
        {
            Name = name;
        }


        public void PerformClick()
        {
            Console.WriteLine($"\n[{Name}] Button Pressed!");


            Click(this, Name);
        }
    }

    class FormHandler
    {
        public void OnClick(object sender, string name)
        {
            Console.WriteLine($"[FORM] {name} handled.");
        }
    }


    class ClickLogger
    {
        public void LogClick(object sender, string name)
        {
            Console.WriteLine($"[LOGGER] {name} logged.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Button btnSave = new Button("Save");


            FormHandler form = new FormHandler();
            ClickLogger logger = new ClickLogger();


            btnSave.Click += form.OnClick;
            btnSave.Click += logger.LogClick;


            btnSave.Click += (sender, name) =>
            {
                Console.WriteLine($"[LAMBDA] {name} clicked!");
            };

            btnSave.PerformClick();

        }
    }
}