using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1;

public partial class FormLocomotive : Form
{
    private readonly CanvasForLocomotive _canvas;
    private DirectionType _checkBordersState;

    public FormLocomotive()
    {
        InitializeComponent();
        _canvas = new CanvasForLocomotive();
        _canvas.SetPictureSize(pictureBoxLocomotive.Width, pictureBoxLocomotive.Height);
        _checkBordersState = DirectionType.None;
    }

    private void Draw() => pictureBoxLocomotive.Image = _canvas.DrawCanvas();

    private void buttonCreate_Click(object sender, EventArgs e)
    {
        Random random = new();
        DrawningLocomotive locomotive = new();
        locomotive.Init(random.Next(100, 300), random.Next(1000, 3000), Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)));
        if (_canvas.InsertLocomotive(locomotive))
        {
            _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100));
            Draw();
        }
    }

    private void ButtonMove_Click(object sender, EventArgs e)
    {
        string name = ((Button)sender)?.Name ?? string.Empty;
        DirectionType direction = DirectionType.None;
        switch (name)
        {
            case "buttonUp": direction = DirectionType.Up; break;
            case "buttonDown": direction = DirectionType.Down; break;
            case "buttonLeft": direction = DirectionType.Left; break;
            case "buttonRight": direction = DirectionType.Right; break;
        }
        if (_canvas.MoveTransport(direction)) Draw();
    }

    private void buttonCheckBorders_Click(object sender, EventArgs e)
    {
        Random random = new();
        switch (_checkBordersState)
        {
            case DirectionType.None:
            case DirectionType.Down:
                _canvas.SetLocomotivePosition(random.Next(10, 100) - 1000, random.Next(10, 100));
                _checkBordersState = DirectionType.Left;
                break;
            case DirectionType.Left:
                _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100) - 1000);
                _checkBordersState = DirectionType.Up;
                break;
            case DirectionType.Up:
                _canvas.SetLocomotivePosition(random.Next(10, 100) + pictureBoxLocomotive.Width, random.Next(10, 100));
                _checkBordersState = DirectionType.Right;
                break;
            case DirectionType.Right:
                _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100) + pictureBoxLocomotive.Height);
                _checkBordersState = DirectionType.Down;
                break;
        }
        Draw();
    }
}
