using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

public class RoundedButton : Button
{
    // Raza colțurilor rotunjite
    public int BorderRadius { get; set; } = 20;

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);

        // Crearea unui path pentru colțuri rotunjite
        GraphicsPath path = new GraphicsPath();
        path.AddArc(0, 0, BorderRadius, BorderRadius, 180, 90);
        path.AddArc(Width - BorderRadius - 1, 0, BorderRadius, BorderRadius, 270, 90);
        path.AddArc(Width - BorderRadius - 1, Height - BorderRadius - 1, BorderRadius, BorderRadius, 0, 90);
        path.AddArc(0, Height - BorderRadius - 1, BorderRadius, BorderRadius, 90, 90);
        path.CloseFigure();

        // Setează conturul butonului (border) și fundalul
        this.Region = new Region(path);
        pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        pevent.Graphics.FillPath(new SolidBrush(BackColor), path);
        pevent.Graphics.DrawPath(new Pen(ForeColor), path);

        // Afișează textul pe buton
        TextRenderer.DrawText(pevent.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
