
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Dictionary
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "About Dictionary";
            this.Size = new Size(550, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 248);

            Panel header = new Panel();
            header.Size = new Size(550, 100);
            header.Location = new Point(0, 0);
            header.BackColor = Color.FromArgb(35, 45, 65);
            this.Controls.Add(header);

            Label title = new Label();
            title.Text = "DICTIONARY";
            title.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Size = new Size(500, 50);
            title.Location = new Point(25, 20);
            title.TextAlign = ContentAlignment.MiddleCenter;
            header.Controls.Add(title);

            Panel infoPanel = new Panel();
            infoPanel.Location = new Point(25, 120);
            infoPanel.Size = new Size(485, 290);
            infoPanel.BackColor = Color.White;
            infoPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(infoPanel);

            Label information = new Label();
            information.Text =
                "PROGRAM INFORMATION\n\n" +
                "Program Name: Толь бичиг\n" +
                "Version: 1.0\n" +
                "Dictionary Type: Англи - Монгол\n" +
                "Оюутны код: M.SW24D002\n" +
                "Оюутны нэр: М.Учрал\n\n" +
                "COPYRIGHT © 2026\n";

            information.Font = new Font("Segoe UI", 11);
            information.ForeColor = Color.FromArgb(35, 45, 65);
            information.Location = new Point(25, 20);
            information.Size = new Size(435, 255);
            infoPanel.Controls.Add(information);

            Button btnClose = new Button();
            btnClose.Text = "CLOSE";
            btnClose.Size = new Size(130, 40);
            btnClose.Location = new Point(195, 430);
            btnClose.BackColor = Color.FromArgb(35, 45, 65);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (sender, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }
}
