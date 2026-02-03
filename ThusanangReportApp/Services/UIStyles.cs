//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ThusanangReportApp.Services
{
    /// <summary>
    /// Handles all reusable UI styling for consistency across forms.
    /// </summary>
    public static class UIStyles
    {
        // 🎨 App colour theme
        public static readonly Color PrimaryBlue = ColorTranslator.FromHtml("#1E88E5");
        public static readonly Color AccentGreen = ColorTranslator.FromHtml("#43A047");
        public static readonly Color AccentRed = ColorTranslator.FromHtml("#E53935");
        public static readonly Color GreyColor = ColorTranslator.FromHtml("#757575");
        public static readonly Color CardBackground = Color.White;
        public static readonly Color FontDark = ColorTranslator.FromHtml("#212121");
        public static readonly Color FontLight = Color.White;

        // 🖋 Fonts
        public static readonly Font HeaderFont = new Font("Segoe UI", 18, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 8, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font ItalicFont = new Font("Segoe UI", 9, FontStyle.Italic);

        /// <summary>
        /// Draws a smooth gradient background (used on all forms).
        /// </summary>
        public static void ApplyGradientBackground(Form form)
        {
            form.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    form.ClientRectangle,
                    ColorTranslator.FromHtml("#E3F2FD"),
                    ColorTranslator.FromHtml("#BBDEFB"),
                    45f))
                {
                    e.Graphics.FillRectangle(brush, form.ClientRectangle);
                }
            };
        }

        // 🧾 Label styling helpers
        public static void StyleHeaderLabel(Label lbl)
        {
            lbl.Font = HeaderFont;
            lbl.ForeColor = FontDark; // Changed to dark for better visibility
        }

        public static void StyleBodyLabel(Label lbl)
        {
            lbl.Font = BodyFont;
            lbl.ForeColor = FontDark;
        }

        // 🎛 Button styling
        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = PrimaryBlue;
            btn.ForeColor = FontLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = BodyFont;
        }

        public static void StyleSuccessButton(Button btn)
        {
            btn.BackColor = AccentGreen;
            btn.ForeColor = FontLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = BodyFont;
        }

        public static void StyleGreyButton(Button btn)
        {
            btn.BackColor = GreyColor;
            btn.ForeColor = FontLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = BodyFont;
            
            // Add hover effect
            btn.MouseEnter += (s, e) => btn.BackColor = ColorTranslator.FromHtml("#616161");
            btn.MouseLeave += (s, e) => btn.BackColor = GreyColor;
        }

        // 🧠 Card helper for rounded tiles
        public static Panel CreateCard(string title, string desc, Image icon, Color borderColor)
        {
            var panel = new Panel
            {
                Size = new Size(250, 180),
                BackColor = CardBackground,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Rounded border + shadow
            panel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                    borderColor, 2, ButtonBorderStyle.Solid,
                    borderColor, 2, ButtonBorderStyle.Solid,
                    borderColor, 2, ButtonBorderStyle.Solid,
                    borderColor, 2, ButtonBorderStyle.Solid);
            };

            // Icon
            var pic = new PictureBox
            {
                Image = icon,
                Size = new Size(48, 48),
                Location = new Point(15, 15),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Font = TitleFont,
                ForeColor = borderColor,
                Location = new Point(75, 25),
                AutoSize = true
            };

            // Description
            var lblDesc = new Label
            {
                Text = desc,
                Font = BodyFont,
                ForeColor = FontDark,
                Location = new Point(15, 70),
                Size = new Size(220, 90)
            };

            panel.Controls.Add(pic);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDesc);

            return panel;
        }
    }
}

