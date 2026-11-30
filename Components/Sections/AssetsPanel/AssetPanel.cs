using Hades_Map_Editor.Data;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace Hades_Map_Editor.AssetsSection
{
    public class CroppedPictureBox:  PictureBox
{
    public Image Tilesheet { get; set; }
    public Rectangle CropArea { get; set; }

    public CroppedPictureBox()
    {
        // Prevents flickering and speeds up rendering
        this.SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Tilesheet == null || CropArea.IsEmpty)
        {
            base.OnPaint(e);
            return;
        }

        // Fast pixel-art / sprite rendering settings
        e.Graphics.CompositingMode = CompositingMode.SourceOver; // Use SourceCopy if sprites have no transparency
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighSpeed;

        // Draws ONLY the cropped section directly onto the PictureBox surface
        e.Graphics.DrawImage(
            Tilesheet,
            this.ClientRectangle,
            CropArea,
            GraphicsUnit.Pixel);
    }
}
public class AssetPanel : Panel, IComponent
    {
        private Asset _asset;
        public int index;
        CroppedPictureBox picture;
        Label name;
        public bool isSelected = false;
        ContextMenu assetContextMenu;
        MenuItem create, replace;
        public AssetPanel(int index)
        {
            this.index = index;
            Initialize();
            Populate();
            //properties = new ThingTextProperties(this, panel);
        }
        public void Initialize()
        {

            name = new Label();
            name.Dock = DockStyle.Bottom;
            picture = new CroppedPictureBox();
            picture.SizeMode = PictureBoxSizeMode.AutoSize;
            BorderStyle = BorderStyle.FixedSingle;

            assetContextMenu = new ContextMenu();
            create = assetContextMenu.MenuItems.Add("Create Element");
            replace = assetContextMenu.MenuItems.Add("Replace Selected Element");

            Controls.Add(name);
            Controls.Add(picture);
        }
        public void Populate()
        {
            picture.Click += (s, e) => AssetPanel_Click(s, e);
            name.Click += (s, e) => AssetPanel_Click(s, e);
            //picture.Paint += (s, e) => AssetPanel_Paint(s, e);
            //name.Paint += (s, e) => AssetPanel_Paint(s, e);
            
            picture.ContextMenu = assetContextMenu;

            create.Click += (s, e) => AssetContextMenu_Click(s, e);
        }
        public void SetImage(Asset a, Size s, bool refresh)
        {
            this._asset = a;
            this.name.Text = a.name;
            picture.Tilesheet = Utility.LoadTilesheet(AssetsManager.GetInstance(), a.assetpath);
            picture.CropArea = a.GetRect();
            if (refresh)
            {
                picture.Refresh();
                name.Refresh();
                this.Refresh();
            }
        }

        private void AssetPanel_Click(object sender, EventArgs e)
        {
            FormManager.GetInstance().GetAssetsPanel().GetCurrentTab().SetCurrentAsset(_asset);
        }
        private void AssetContextMenu_Click(object sender, EventArgs e)
        {
            FormManager formManager = FormManager.GetInstance();
        }
        private void AssetPanel_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            System.Drawing.Point point = new System.Drawing.Point(e.X, e.Y);
            switch (e.Button)
            {
                case MouseButtons.Left:
                    {
                        LeftMouseDown(point);
                    }
                    break;
                case MouseButtons.Right:
                    {
                        RightMouseDown(point);
                    }
                    break;
            }

        }
        private void LeftMouseDown(System.Drawing.Point point)
        {
            isSelected = true;
            FormManager formManager = FormManager.GetInstance();
            formManager.GetAssetsPanel().GetCurrentTab().SelectAsset(this);
            formManager.GetAssetsPanel().GetCurrentTab().SelectAsset(this);
            Refresh();
            Console.WriteLine("Left:" + point.ToString());
        }
        private void RightMouseDown(System.Drawing.Point point)
        {
            System.Drawing.Point adjustedPoint = new System.Drawing.Point(point.X - HorizontalScroll.Value, point.Y - VerticalScroll.Value);
            assetContextMenu.Show(this, adjustedPoint);//places the menu at the pointer position
            Console.WriteLine("Right:" + adjustedPoint.ToString());
        }

        /*public void Select(int selectedId)
        {
            properties.Load(elementManager.GetElement(selectedId).info);
            this.selectedId = selectedId;
        }*/
        /*public void CheckActive(bool value)
        {
            if(selectedId != 0)
            {
                elementManager.GetElement(selectedId).info.Active = value;
            }
        }*/
    }
}
