using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

namespace Graphics;

/// <summary>
/// A simple perspective camera adapted for single elevation 3D games.
/// </summary>
public class FirstPersonFloorCamera : Camera<Vector3>
{
    private Vector3 _position;
    public override Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            UpdateViewMatrix();
        }
    }

    private float _rotation;

    public override float Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            UpdateViewMatrix();
        }
    }
    public override float Zoom { get; set; }
    public override float MinimumZoom { get; set; }
    public override float MaximumZoom { get; set; }
    public override RectangleF BoundingRectangle { get; }
    public override Vector3 Origin { get; set; }
    public override Vector3 Center { get; }

    private ViewportAdapter _viewportAdapter;
    public ViewportAdapter ViewportAdapter
    {
        get => _viewportAdapter;
        set
        {
            _viewportAdapter = value;
            UpdateProjectionMatrix();
        }
    }
    
    private int _fieldOfView = 70;
    public int FieldOfView
    {
        get => _fieldOfView;
        set
        {
            _fieldOfView = value;
            UpdateProjectionMatrix();
        }
    }

    private Matrix _projectionMatrix;
    private Matrix _viewMatrix;

    public Matrix ProjectionMatrix
    {
        get => _projectionMatrix;
    }
    
    public FirstPersonFloorCamera(GraphicsDevice graphicsDevice)
    {
        _viewportAdapter = new DefaultViewportAdapter(graphicsDevice);
        UpdateProjectionMatrix();
        UpdateViewMatrix();
    }

    public FirstPersonFloorCamera(ViewportAdapter viewportAdapter)
    {
        _viewportAdapter = viewportAdapter;
        UpdateProjectionMatrix();
        UpdateViewMatrix();
    }
    
    public override void Move(Vector3 direction)
    {
        Position += direction;
    }

    public override void Rotate(float deltaRadians)
    {
        Rotation += deltaRadians;
    }

    public override void ZoomIn(float deltaZoom)
    {
        throw new System.NotImplementedException();
    }

    public override void ZoomOut(float deltaZoom)
    {
        throw new System.NotImplementedException();
    }

    public override void LookAt(Vector3 position)
    {
        var direction = Vector3.Normalize(new Vector3(position.X, _position.Y, position.Z) - _position);
        Rotation = Math.Abs(Vector3.Dot(direction, Vector3.Right)) > 0 ? MathF.Asin(Vector3.Dot(direction, Vector3.Right)) : MathF.Acos(Vector3.Dot(direction, Vector3.Forward));
    }

    public override Vector3 WorldToScreen(Vector3 worldPosition)
    {
        throw new System.NotImplementedException();
    }

    public override Vector3 ScreenToWorld(Vector3 screenPosition)
    {
        throw new System.NotImplementedException();
    }

    public override Matrix GetViewMatrix()
    {
        return _viewMatrix;
    }

    public override Matrix GetInverseViewMatrix()
    {
        throw new System.NotImplementedException();
    }

    public override BoundingFrustum GetBoundingFrustum()
    {
        return new BoundingFrustum(ProjectionMatrix);
    }

    public override ContainmentType Contains(Vector2 vector2)
    {
        throw new System.NotImplementedException();
    }

    public override ContainmentType Contains(Rectangle rectangle)
    {
        throw new System.NotImplementedException();
    }

    private void UpdateViewMatrix()
    {
        _viewMatrix = Matrix.CreateLookAt(_position, _position + new Vector3(-1 * -MathF.Sin(_rotation), 0, -1 * MathF.Cos(_rotation)), Vector3.Up);
    }
    
    private void UpdateProjectionMatrix()
    {
        _projectionMatrix = Matrix.CreatePerspectiveFieldOfView(
            _fieldOfView / 180f * MathF.PI,
            _viewportAdapter.Viewport.AspectRatio,
            0.01f, 300.0f
        );
    }
}