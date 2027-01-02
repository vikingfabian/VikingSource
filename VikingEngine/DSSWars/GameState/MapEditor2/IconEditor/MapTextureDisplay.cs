using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.Map.MapModels;
using VikingEngine.HUD.RichBox;
using VikingEngine.LootFest.GO.WeaponAttack;
using VikingEngine.Physics;

namespace VikingEngine.Core.DSSWars.GameState.MapEditor2.IconEditor
{
    class MapTextureDisplay
    {

        /// <summary>
        /// Max preview texture side. The ScaleUp pass makes the icon grid 16x larger,
        /// and a full-resolution texture exceeds Vulkan's allocation limits (VK_ERROR_OUT_OF_DEVICE_MEMORY).
        /// </summary>
        private const int MaxPreviewTextureSize = 4096;
        private int _iconSampleStep = 1;
        private bool _isTextureOwned = false;
        private readonly Graphics.ImageAdvanced _image, _fog = null;
        private Vector2 _textureSize;
        public float _zoom = 1;
        private readonly Vector2 _topLeft;
        public float Scale = 1;
        public FactionPixelTexture _texture;

        //bool hiddenMap;

        public MapTextureDisplay(Vector2 pos, bool hiddenMap)
        {

            _topLeft = pos;
            _texture = new FactionPixelTexture(-1, false, FactionMapFilter.Terrain);
            _image = new Graphics.ImageAdvanced(SpriteName.NO_IMAGE, pos, Vector2.One, ImageLayers.Lay8, false, !hiddenMap);
            if (hiddenMap)
            {
                _fog = new Graphics.ImageAdvanced(SpriteName.NO_IMAGE, pos, Vector2.One, ImageLayers.Lay7, false);
                new Timer.AsynchActionTrigger(() => {
                    var bgTex = Ref.main.Content.Load<Texture2D>(DssLib.ContentDir + "unknown map small");
                    _fog.Texture = bgTex;
                    _fog.SetFullTextureSource();
                }, true);
            }
        }

        public void removeFog()
        {
            if (_fog != null && _fog.Visible)
            {
                _fog.Visible = false;
                _image.AddToRender();
            }
        }

        public bool IsRevealed()
        {
            return _fog == null || !_fog.Visible;
        }

        public void ResetPos()
        {
            _image.position = _topLeft;
        }

        public void UserInput(InputMap input, bool mouseOverHud)
        {
            if ( !mouseOverHud)
            {
                if (input.mousePan.IsDown)
                {
                    _image.position += Input.Mouse.MoveDistance + input.moveCursor.direction;
                }
                _image.position -= input.move.directionAndTime * 4f;

              
                float oldZoom =_zoom;

                _zoom = Bound.Set(_zoom + input.ZoomValue() * -0.014f * _zoom, 0.25f, 4f);

               
                if (_zoom != oldZoom)
                {
                    float zoomRatio = _zoom / oldZoom;

                    var mousePos = Input.Mouse.Position;
                    _image.position = mousePos - (mousePos - _image.position) * zoomRatio;
                }

            }
            _image.size = _textureSize * _zoom * Scale;

            if (_fog != null)
            {
                _fog.position = _image.position;
                _fog.size = _image.size;

            }
        }

        public bool PointerToTilePos(Vector2 pointer, IntVector2 tileSize, out IntVector2 tilePos)
        {
            tilePos = IntVector2.Zero;
            var ar = _image.Area;
            if (ar.IntersectPoint(pointer))
            {
                tilePos.Vec = ar.PositionToPercent(pointer) * tileSize.Vec;
                return true;
            }
            return false;
        }

        public Vector2 TileToScreenPos(IntVector2 tilePos, IntVector2 tileSize)
        {
           return _image.Area.PercentToPosition(tilePos.Vec / tileSize.Vec);
        }

        public VectorRect area()
        {
            return _image.Area;
        }

        public void Generate()
        {
            if (!_isTextureOwned)
            {
                _texture.texture = null;
            }
            _texture.initTexture();
            _isTextureOwned = true;
            _texture.filter = arraylib.HasMembers(DssRef.world.cities)? FactionMapFilter.FactionCols : FactionMapFilter.Terrain;
            _texture.refreshWorld();
           
            _image.Texture = _texture.texture;
            _image.SetFullTextureSource();
            
            Scale = 1;
            _textureSize = new Vector2(_texture.texture.Width, _texture.texture.Height);
            //_image.size = _textureSize * _zoom * Scale;
            _image.Visible = true;
        }


        public void GenerateNodes(NodeMap map)
        {
            if (_isTextureOwned && _texture.texture != map.texture)
            {
                Graphics.GpuResourceSync.Release(_texture.texture);
            }
            _texture.texture = map.texture;
            _isTextureOwned = false;
            _image.Texture = map.texture;
            _image.SetFullTextureSource();
            
            Scale = 4;
            _textureSize = new Vector2(_texture.texture.Width, _texture.texture.Height);
            //_image.size = _textureSize * _zoom * Scale;
            _image.Visible = true;
        }

        public void GenerateIcon(IconWorldData world)
        {
            IntVector2 gridSize = world.iconGrid.Size;
            int maxSide = Math.Max(gridSize.X, gridSize.Y);
            _iconSampleStep = Math.Max(1, (maxSide + MaxPreviewTextureSize - 1) / MaxPreviewTextureSize);
            IntVector2 texSize = new IntVector2(
                (gridSize.X + _iconSampleStep - 1) / _iconSampleStep,
                (gridSize.Y + _iconSampleStep - 1) / _iconSampleStep);

            var previousTexture = _isTextureOwned ? _texture.texture : null;
            _texture.texture = new Graphics.PixelTexture(texSize);
            _isTextureOwned = true;
            Graphics.GpuResourceSync.Release(previousTexture);

            RefreshTexture(world);

            _image.Texture = _texture.texture;
            _image.SetFullTextureSource();
            // Use the logical grid size so on-screen size and tile picking are unchanged
            _textureSize = gridSize.Vec;
            Scale = 2;

            //_image.size = _textureSize * _zoom * Scale;
            _image.Visible = true;
        }

        public void RefreshTexture(IconWorldData world)
        {
            var texture = _texture.texture;
            var grid = world.iconGrid;
            int step = _iconSampleStep;

            for (int y = 0; y < texture.Height; y++)
            {
                int gy = Math.Min(y * step, grid.Size.Y - 1);
                for (int x = 0; x < texture.Width; x++)
                {
                    int gx = Math.Min(x * step, grid.Size.X - 1);
                    texture.SetPixel(x, y, grid.Get(gx, gy).color);
                }
            }

            texture.ApplyPixelsToTexture();
        }

        public void Hide()
        {
            _image.Visible = false;
        }
    }
}
