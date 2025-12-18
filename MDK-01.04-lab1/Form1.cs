using System.Runtime.InteropServices;

namespace MDK_01._04_lab1
{
    public partial class Form1 : Form
    {

        [DllImport("user32.dll")]
        public static extern bool MessageBeep(uint uType);

        [DllImport("kernel32.dll")]
        public static extern bool Beep(uint dwFreq, uint dwDuration);




        const uint MB_OK = 0x00000000;
        const uint MB_ICONERROR = 0x00000010;
        const uint MB_ICONQUESTION = 0x00000020;
        const uint MB_ICONWARNING = 0x00000030;
        const uint MB_ICONINFORMATION = 0x00000040;

        private bool isPlaying = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread soundThread = new Thread(PlaySounds);
            soundThread.Start();
        }

        private void PlaySounds()
        {
            for (int i = 0; i < 5; i++)
            {
                Beep(500 + (uint)(i * 100), 300);
                Thread.Sleep(400);
                switch (i % 5)
                {
                    case 0: MessageBeep(MB_OK); break;
                    case 1: MessageBeep(MB_ICONERROR); break;
                    case 2: MessageBeep(MB_ICONQUESTION); break;
                    case 3: MessageBeep(MB_ICONWARNING); break;
                    case 4: MessageBeep(MB_ICONINFORMATION); break;
                }
                Thread.Sleep(500);
            }
        }
    }
}
