using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
namespace MatriceLeduri
{
    public class Form1 : Form
    {
    private RoundButton[,] leds = new RoundButton[8, 8];
        private TextBox binaryOutput;
        public Form1()
        {
