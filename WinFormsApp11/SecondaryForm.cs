using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp11
{
    public partial class SecondaryForm : Form
    {
        public SecondaryForm()
        {
            InitializeComponent();
            CreateWindow();
        }

        private void CreateWindow()
        {
            this.Text = "Дополнительное окно";
            this.Size = new System.Drawing.Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.FormClosing += SecondaryForm_FormClosing;
        }

        private void SecondaryForm_FormClosing(object sender, FormClosingEventArgs e){}
    }
}