using FinDashFrontEnd.Theme;

namespace FinDashFrontEnd.Controls;

/// <summary>
/// Fondo animado de la pantalla de inicio: manchas de color suaves y una "red" de puntos que
/// se mueven solos, se apartan del mouse, se unen a él con líneas y se desplazan con efecto de
/// profundidad al hacer scroll. <see cref="Pulse"/> lanza una onda que empuja los puntos.
/// Se dibuja con Microsoft.Maui.Graphics (sin paquetes extra) y no recibe toques
/// (InputTransparent), así que no tapa los botones.
/// </summary>
public sealed class InteractiveBackdrop : GraphicsView, IDrawable
{
    const int NodeCount = 26;
    const float LinkDistance = 110, PointerRadius = 150;

    sealed class Node { public float X, Y, Vx, Vy, BaseVx, BaseVy, Size, Depth; }
    sealed class Ripple { public float X, Y, Age; }

    readonly List<Node> _nodes = [];
    readonly List<Ripple> _ripples = [];
    readonly Random _rand = new();
    readonly System.Diagnostics.Stopwatch _clock = new();
    bool _running;
    double _lastFrame;
    PointF? _pointer;
    float _scroll, _time, _width, _height;

    public InteractiveBackdrop()
    {
        Drawable = this;
        InputTransparent = true;
        BackgroundColor = Colors.Transparent;

        // Solo se anima mientras la pantalla está a la vista, para no gastar batería.
        Loaded += (_, _) =>
        {
            Motion.Changed += OnMotionChanged;
            HookPointer();
            if (Motion.Reduced) return;
            Start();
            Pulse();
        };
        Unloaded += (_, _) =>
        {
            Motion.Changed -= OnMotionChanged;
            Stop();
        };
    }

    // "Reducir animaciones" en Ajustes: el fondo se apaga y queda vacío, o vuelve a arrancar.
    void OnMotionChanged(object? sender, EventArgs e)
    {
        if (!Motion.Reduced) { Start(); return; }
        Stop();
        _nodes.Clear();
        _ripples.Clear();
        Invalidate();
    }

#if WINDOWS
    object? _hookedParent;
#endif

    /// <summary>
    /// En Windows escucha el mouse en el contenedor de la página, también sobre botones y
    /// tarjetas (handledEventsToo), y lo pasa al fondo. En el teléfono no hay mouse.
    /// </summary>
    void HookPointer()
    {
#if WINDOWS
        if ((Parent as VisualElement)?.Handler?.PlatformView is not Microsoft.UI.Xaml.UIElement parent
            || Handler?.PlatformView is not Microsoft.UI.Xaml.UIElement self
            || ReferenceEquals(_hookedParent, parent)) return;
        _hookedParent = parent;

        // Un panel sin fondo no recibe el mouse en sus espacios vacíos.
        if (parent is Microsoft.UI.Xaml.Controls.Panel { Background: null } panel)
            panel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);

        Point At(Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            var p = e.GetCurrentPoint(self).Position;
            return new Point(p.X, p.Y);
        }
        parent.AddHandler(Microsoft.UI.Xaml.UIElement.PointerMovedEvent,
            new Microsoft.UI.Xaml.Input.PointerEventHandler((_, e) => PointerAt(At(e))), true);
        parent.AddHandler(Microsoft.UI.Xaml.UIElement.PointerExitedEvent,
            new Microsoft.UI.Xaml.Input.PointerEventHandler((_, _) => PointerAt(null)), true);
        parent.AddHandler(Microsoft.UI.Xaml.UIElement.PointerPressedEvent,
            new Microsoft.UI.Xaml.Input.PointerEventHandler((_, e) => Pulse(At(e))), true);
#endif
    }

    /// <summary>Arranca la animación. Llamar en OnAppearing.</summary>
    public void Start()
    {
        if (_running) return;
        _running = true;
        _lastFrame = 0;
        _clock.Restart();
        // El ticker de animaciones de MAUI va al ritmo de la pantalla (~60 cuadros por segundo).
        // Un IDispatcherTimer de 33 ms en Windows da ~21 irregulares y el movimiento se ve a saltos.
        new Animation(_ => Step(), 0, 1).Commit(this, "Backdrop", rate: 16, length: 1000, repeat: () => _running);
    }

    /// <summary>Detiene la animación para no gastar batería. Llamar en OnDisappearing.</summary>
    public void Stop()
    {
        _running = false;
        this.AbortAnimation("Backdrop");
    }

    /// <summary>Posición del mouse sobre el fondo, o null cuando sale.</summary>
    public void PointerAt(Point? position) =>
        _pointer = position is { } p ? new PointF((float)p.X, (float)p.Y) : null;

    /// <summary>Mueve los puntos con el scroll; los "más cercanos" se mueven más (profundidad).</summary>
    public void ScrollTo(double y)
    {
        var delta = (float)y - _scroll;
        _scroll = (float)y;
        foreach (var n in _nodes) n.Y -= delta * n.Depth * 0.5f;
    }

    /// <summary>Onda expansiva que empuja los puntos. Sin posición, sale de la parte de arriba.</summary>
    public void Pulse(Point? at = null)
    {
        if (!_running) return;
        var x = at is { } p ? (float)p.X : _width / 2;
        var y = at is { } q ? (float)q.Y : _height / 4;
        _ripples.Add(new Ripple { X = x, Y = y });
        foreach (var n in _nodes)
        {
            float dx = n.X - x, dy = n.Y - y;
            var d = MathF.Max(20, MathF.Sqrt(dx * dx + dy * dy));
            var push = 7f * MathF.Min(1, 180 / d);
            n.Vx += dx / d * push;
            n.Vy += dy / d * push;
        }
    }

    void Step()
    {
        _width = (float)Width;
        _height = (float)Height;
        if (_width <= 0 || _height <= 0) return;

        // El movimiento depende del tiempo real, no de cuántos cuadros hubo: k = 1 equivale a un
        // cuadro de 1/30 s, que es la escala con la que se ajustaron las constantes.
        var now = _clock.Elapsed.TotalSeconds;
        var dt = (float)Math.Min(0.1, now - _lastFrame);
        _lastFrame = now;
        if (dt <= 0) return;
        var k = dt * 30f;
        var settle = 1 - MathF.Pow(0.96f, k);
        _time += dt;

        while (_nodes.Count < NodeCount) _nodes.Add(NewNode());

        foreach (var n in _nodes)
        {
            if (_pointer is { } p)
            {
                float dx = n.X - p.X, dy = n.Y - p.Y;
                var d = MathF.Sqrt(dx * dx + dy * dy);
                if (d is > 1 and < PointerRadius)
                {
                    var push = 0.6f * k * (1 - d / PointerRadius);
                    n.Vx += dx / d * push;
                    n.Vy += dy / d * push;
                }
            }

            // La velocidad vuelve poco a poco a la deriva lenta de cada punto.
            n.Vx += (n.BaseVx - n.Vx) * settle;
            n.Vy += (n.BaseVy - n.Vy) * settle;
            n.X += n.Vx * k;
            n.Y += n.Vy * k;

            // Lo que sale por un lado entra por el otro.
            if (n.X < -20) n.X += _width + 40; else if (n.X > _width + 20) n.X -= _width + 40;
            if (n.Y < -20) n.Y += _height + 40; else if (n.Y > _height + 20) n.Y -= _height + 40;
        }

        foreach (var r in _ripples) r.Age += dt;
        _ripples.RemoveAll(r => r.Age > 1.2f);

        Invalidate();
    }

    Node NewNode()
    {
        var depth = 0.3f + (float)_rand.NextDouble() * 0.7f;
        var vx = ((float)_rand.NextDouble() - 0.5f) * 0.5f;
        var vy = ((float)_rand.NextDouble() - 0.5f) * 0.5f;
        return new Node
        {
            X = (float)_rand.NextDouble() * _width,
            Y = (float)_rand.NextDouble() * _height,
            Vx = vx, Vy = vy, BaseVx = vx, BaseVy = vy,
            Size = 1.5f + depth * 2.5f,
            Depth = depth,
        };
    }

    public void Draw(ICanvas canvas, RectF rect)
    {
        if (Motion.Reduced) return;
        var primary = ThemeManager.Get("PrimaryColor");

        // Manchas de color que flotan despacio y siguen un poco al mouse.
        var (ox, oy) = _pointer is { } p ? ((p.X - rect.Width / 2) * 0.04f, (p.Y - rect.Height / 2) * 0.04f) : (0f, 0f);
        DrawOrb(canvas, rect.Width * 0.15f + 30 * MathF.Sin(_time * 0.3f) + ox, rect.Height * 0.12f + 20 * MathF.Cos(_time * 0.25f) + oy,
            rect.Width * 0.55f, primary.WithAlpha(0.20f));
        DrawOrb(canvas, rect.Width * 0.9f + 25 * MathF.Cos(_time * 0.2f) - ox * 1.5f, rect.Height * 0.45f + 30 * MathF.Sin(_time * 0.22f) - oy * 1.5f,
            rect.Width * 0.5f, ThemeManager.Get("Series3Color").WithAlpha(0.16f));
        DrawOrb(canvas, rect.Width * 0.3f + 35 * MathF.Sin(_time * 0.18f) + ox * 2, rect.Height * 0.85f + 20 * MathF.Cos(_time * 0.3f) + oy * 2,
            rect.Width * 0.5f, ThemeManager.Get("Series5Color").WithAlpha(0.12f));

        // Líneas entre puntos cercanos y hacia el mouse.
        canvas.StrokeSize = 1;
        for (var i = 0; i < _nodes.Count; i++)
        {
            var a = _nodes[i];
            for (var j = i + 1; j < _nodes.Count; j++)
            {
                var b = _nodes[j];
                var d = Distance(a.X, a.Y, b.X, b.Y);
                if (d >= LinkDistance) continue;
                canvas.StrokeColor = primary.WithAlpha(0.22f * (1 - d / LinkDistance));
                canvas.DrawLine(a.X, a.Y, b.X, b.Y);
            }
            if (_pointer is { } m && Distance(a.X, a.Y, m.X, m.Y) is var dm && dm < PointerRadius)
            {
                canvas.StrokeColor = primary.WithAlpha(0.5f * (1 - dm / PointerRadius));
                canvas.DrawLine(a.X, a.Y, m.X, m.Y);
            }
        }

        foreach (var n in _nodes)
        {
            canvas.FillColor = primary.WithAlpha(0.25f + 0.45f * n.Depth);
            canvas.FillCircle(n.X, n.Y, n.Size);
        }

        // Ondas que crecen y se desvanecen.
        canvas.StrokeSize = 2;
        foreach (var r in _ripples)
        {
            canvas.StrokeColor = primary.WithAlpha(0.45f * (1 - r.Age / 1.2f));
            canvas.DrawCircle(r.X, r.Y, 16 + r.Age * 240);
        }
    }

    static void DrawOrb(ICanvas canvas, float x, float y, float radius, Color color)
    {
        var bounds = new RectF(x - radius, y - radius, radius * 2, radius * 2);
        canvas.SetFillPaint(new RadialGradientPaint
        {
            StartColor = color,
            EndColor = color.WithAlpha(0),
            Center = new Point(0.5, 0.5),
            Radius = 0.5,
        }, bounds);
        canvas.FillEllipse(bounds);
    }

    static float Distance(float x1, float y1, float x2, float y2)
    {
        float dx = x1 - x2, dy = y1 - y2;
        return MathF.Sqrt(dx * dx + dy * dy);
    }
}
