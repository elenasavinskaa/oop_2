using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1;

public class CanvasForLocomotive
{
    private DrawningLocomotive? _drawningLocomotive;
    private int? _canvasWidth;
    private int? _canvasHeight;

    public void SetPictureSize(int width, int height)
    {
        _canvasWidth = width;
        _canvasHeight = height;
    }

    public bool InsertLocomotive(DrawningLocomotive locomotive)
    {
        if (!_canvasWidth.HasValue || !_canvasHeight.HasValue) return false;
        if (locomotive.DrawningWidth > _canvasWidth.Value || locomotive.DrawningHeight > _canvasHeight.Value) return false;
        _drawningLocomotive = locomotive;
        return true;
    }

    public void SetLocomotivePosition(int x, int y)
    {
        if (!_canvasWidth.HasValue || !_canvasHeight.HasValue || _drawningLocomotive is null) return;
        if (x < 0) x = 0;
        if (x + _drawningLocomotive.DrawningWidth > _canvasWidth.Value) x = _canvasWidth.Value - _drawningLocomotive.DrawningWidth;
        if (y < 0) y = 0;
        if (y + _drawningLocomotive.DrawningHeight > _canvasHeight.Value) y = _canvasHeight.Value - _drawningLocomotive.DrawningHeight;
        _drawningLocomotive.SetPosition(x, y);
    }

    public bool MoveTransport(DirectionType direction)
    {
        if (!_canvasWidth.HasValue || !_canvasHeight.HasValue || _drawningLocomotive is null || !_drawningLocomotive.PosX.HasValue || !_drawningLocomotive.PosY.HasValue || !_drawningLocomotive.LocomotiveStep.HasValue) return false;

        int step = (int)_drawningLocomotive.LocomotiveStep.Value;

        switch (direction)
        {
            case DirectionType.Left:
                if (_drawningLocomotive.PosX.Value - step > 0) { _drawningLocomotive.MoveLeft(); return true; }
                break;
            case DirectionType.Up:
                if (_drawningLocomotive.PosY.Value - step > 0) { _drawningLocomotive.MoveUp(); return true; }
                break;
            case DirectionType.Right:
                if (_drawningLocomotive.PosX.Value + _drawningLocomotive.DrawningWidth + step <= _canvasWidth.Value) { _drawningLocomotive.MoveRight(); return true; }
                break;
            case DirectionType.Down:
                if (_drawningLocomotive.PosY.Value + _drawningLocomotive.DrawningHeight + step <= _canvasHeight.Value) { _drawningLocomotive.MoveDown(); return true; }
                break;
        }
        return false;
    }

    public Bitmap? DrawCanvas()
    {
        if (!_canvasWidth.HasValue || !_canvasHeight.HasValue) return null;
        Bitmap bmp = new Bitmap(_canvasWidth.Value, _canvasHeight.Value);
        Graphics graphics = Graphics.FromImage(bmp);
        graphics.Clear(Color.White);
        _drawningLocomotive?.DrawTransport(graphics);
        return bmp;
    }
}
