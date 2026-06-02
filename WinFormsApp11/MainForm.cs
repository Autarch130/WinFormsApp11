using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp11
{
    public partial class MainForm : Form
    {
        private SecondaryForm secondaryForm;
        
        private Button moveUpButton;
        private Button moveDownButton;
        private Button moveLeftButton;
        private Button moveRightButton;
        private Button restoreWindowButton;

        public MainForm()
        {
            InitializeComponent();
            CreateControls();
            this.Resize += MainForm_Resize;
        }

        private void CreateControls()
        {
            this.Text = "Управление окном";
            this.MinimumSize = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            moveUpButton = new Button()
            {
                Text = "Вверх",
                Size = new Size(80, 40)
            };
            moveUpButton.Click += MoveUpButton_Click;

            moveDownButton = new Button()
            {
                Text = "Вниз",
                Size = new Size(80, 40)
            };
            moveDownButton.Click += MoveDownButton_Click;

            moveLeftButton = new Button()
            {
                Text = "Влево",
                Size = new Size(80, 40)
            };
            moveLeftButton.Click += MoveLeftButton_Click;

            moveRightButton = new Button()
            {
                Text = "Вправо",
                Size = new Size(80, 40)
            };
            moveRightButton.Click += MoveRightButton_Click;

            restoreWindowButton = new Button()
            {
                Text = "Восстановить окно",
                Size = new Size(160, 40),
                BackColor = Color.LightBlue
            };
            restoreWindowButton.Click += RestoreWindowButton_Click;

            this.Controls.Add(moveUpButton);
            this.Controls.Add(moveDownButton);
            this.Controls.Add(moveLeftButton);
            this.Controls.Add(moveRightButton);
            this.Controls.Add(restoreWindowButton);

            CenterButtons();

            secondaryForm = new SecondaryForm();
            secondaryForm.Show();
        }

        private void CenterButtons()
        {
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            moveUpButton.Location = new Point(centerX - moveUpButton.Width / 2, centerY - 70);

            moveDownButton.Location = new Point(centerX - moveDownButton.Width / 2, centerY + 30);

            moveLeftButton.Location = new Point(centerX - moveLeftButton.Width - 10, centerY - moveLeftButton.Height / 2);

            moveRightButton.Location = new Point(centerX + 10, centerY - moveRightButton.Height / 2);

            restoreWindowButton.Location = new Point(centerX - restoreWindowButton.Width / 2, centerY + 100);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            CenterButtons();
        }

        private void MoveLeftButton_Click(object sender, EventArgs e)
        {
            if (secondaryForm != null && !secondaryForm.IsDisposed)
            {
                secondaryForm.Location = new Point(secondaryForm.Location.X - 10, secondaryForm.Location.Y);
            }
        }

        private void MoveUpButton_Click(object sender, EventArgs e)
        {
            if (secondaryForm != null && !secondaryForm.IsDisposed)
            {
                secondaryForm.Location = new Point(secondaryForm.Location.X, secondaryForm.Location.Y - 10);
            }
        }

        private void MoveRightButton_Click(object sender, EventArgs e)
        {
            if (secondaryForm != null && !secondaryForm.IsDisposed)
            {
                secondaryForm.Location = new Point(secondaryForm.Location.X + 10, secondaryForm.Location.Y);
            }
        }

        private void MoveDownButton_Click(object sender, EventArgs e)
        {
            if (secondaryForm != null && !secondaryForm.IsDisposed)
            {
                secondaryForm.Location = new Point(secondaryForm.Location.X, secondaryForm.Location.Y + 10);
            }
        }

        private void RestoreWindowButton_Click(object sender, EventArgs e)
        {
            if (secondaryForm == null || secondaryForm.IsDisposed)
            {
                secondaryForm = new SecondaryForm();
                secondaryForm.Show();
            }
            else if (!secondaryForm.Visible)
            {
                secondaryForm.Show();
            }
            else
            {
                MessageBox.Show("Дополнительное окно уже открыто.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}