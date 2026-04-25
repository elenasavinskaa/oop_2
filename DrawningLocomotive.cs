namespace WinFormsApp1;

public class DrawningLocomotive
{
    private EntityLocomotive? _entityLocomotive;
    private int? _startPosX;
    private int? _startPosY;
    private readonly int _drawningWidth = 90;
    private readonly int _drawningHeight = 50;

    public int? PosX => _startPosX;
    public int? PosY => _startPosY;
    public double? LocomotiveStep => _entityLocomotive?.Step;
    public int DrawningWidth => _drawningWidth;
    public int DrawningHeight => _drawningHeight;

    public void Init(int speed, double weight, Color bodyColor)
    {
        _entityLocomotive = new EntityLocomotive();
        _entityLocomotive.Init(speed, weight, bodyColor);
        _startPosX = null;
        _startPosY = null;
    }

    public void SetPosition(int x, int y)
    {
        _startPosX = x;
        _startPosY = y;
    }

    public void MoveLeft()
    {
        if (_entityLocomotive is null || !_startPosX.HasValue) return;
        _startPosX -= (int)_entityLocomotive.Step;
    }

    public void MoveRight()
    {
        if (_entityLocomotive is null || !_startPosX.HasValue) return;
        _startPosX += (int)_entityLocomotive.Step;
    }

    public void MoveUp()
    {
        if (_entityLocomotive is null || !_startPosY.HasValue) return;
        _startPosY -= (int)_entityLocomotive.Step;
    }

    public void MoveDown()
    {
        if (_entityLocomotive is null || !_startPosY.HasValue) return;
        _startPosY += (int)_entityLocomotive.Step;
    }

    public void DrawTransport(Graphics g)
    {
        if (_entityLocomotive is null || !_startPosX.HasValue || !_startPosY.HasValue) return;

        int x = _startPosX.Value;
        int y = _startPosY.Value;
        Pen blackPen = new Pen(Color.Black, 2);
        Brush bodyBrush = new SolidBrush(_entityLocomotive.BodyColor);

        g.FillRectangle(bodyBrush, x, y, 90, 35);
        g.DrawRectangle(blackPen, x, y, 90, 35);
        g.FillRectangle(bodyBrush, x + 55, y - 25, 35, 25);
        g.DrawRectangle(blackPen, x + 55, y - 25, 35, 25);
        g.DrawLine(blackPen, x + 55, y - 25, x + 70, y - 35);
        g.DrawLine(blackPen, x + 70, y - 35, x + 90, y - 25);
        g.FillRectangle(Brushes.Gray, x + 15, y - 15, 8, 15);
        g.DrawRectangle(blackPen, x + 15, y - 15, 8, 15);
        g.FillEllipse(Brushes.DimGray, x + 10, y + 35, 15, 15);
        g.DrawEllipse(blackPen, x + 10, y + 35, 15, 15);
        g.FillEllipse(Brushes.Black, x + 15, y + 40, 5, 5);
        g.FillEllipse(Brushes.DimGray, x + 38, y + 35, 15, 15);
        g.DrawEllipse(blackPen, x + 38, y + 35, 15, 15);
        g.FillEllipse(Brushes.Black, x + 43, y + 40, 5, 5);
        g.FillEllipse(Brushes.DimGray, x + 66, y + 35, 15, 15);
        g.DrawEllipse(blackPen, x + 66, y + 35, 15, 15);
        g.FillEllipse(Brushes.Black, x + 71, y + 40, 5, 5);
        g.FillRectangle(Brushes.LightBlue, x + 62, y - 20, 20, 15);
        g.DrawRectangle(blackPen, x + 62, y - 20, 20, 15);
        g.FillRectangle(Brushes.SaddleBrown, x + 65, y + 13, 10, 17);
        g.DrawRectangle(blackPen, x + 65, y + 13, 10, 17);
    }
}