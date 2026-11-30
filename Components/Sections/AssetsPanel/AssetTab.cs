using Hades_Map_Editor.Data;
using Hades_Map_Editor.Managers;
using Hades_Map_Editor.Sections;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hades_Map_Editor.AssetsSection
{
    public class AssetTab : TabPage, IComponent
    {
        private List<Asset> assets;
        private int currentPage;
        private int maxRow = 5, maxColumn = 7, wsize = 100, hsize = 120;
        public AssetPanel[] assetsPanel;
        private AssetPanel currentAsset;
        AssetPanel selectedAssetPanel;
        private Panel scrollPanel;

        public AssetTab(List<Asset> data)
        {
            this.assets = data;
            selectedAssetPanel = null;
            Initialize();
            Populate();
            //properties = new ThingTextProperties(this, panel);
        }
        public void Initialize()
        {
            scrollPanel = new Panel();
            //scrollPanel. += new PaintEventHandler(AssetPanel_Paint);
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;
            currentPage = -1;
            assetsPanel = new AssetPanel[assets.Count];

            for (int i = 0; i < assets.Count; i++)
            {
                AssetPanel panel = new AssetPanel(i);
                assetsPanel[i] = panel;
                assetsPanel[i].Visible = true;

                panel.Size = new System.Drawing.Size(wsize, hsize);
                panel.Location = new System.Drawing.Point((i % maxRow) * wsize, (i / maxRow) * hsize);
                panel.BackColor = (i % 2 == 0) ? System.Drawing.Color.CadetBlue : System.Drawing.Color.Cornsilk;
                scrollPanel.Controls.Add(panel);
            }

            Controls.Add(scrollPanel);
        }

        public void LoadImages()
        {
            scrollPanel.SuspendLayout();
            //using (var semaphore = new SemaphoreSlim(10))
            for (int i = 0; i < assets.Count; i++)
            {
                AssetPanel panel = assetsPanel[i];
                Asset a = assets[i];
                var y = assetsPanel[i].Handle;
  
                panel.SetImage(a, new Size(wsize, wsize), false);
            }
            scrollPanel.ResumeLayout(true);
            scrollPanel.Invalidate();
        }


        public void SetCurrentAsset(Asset a)
        {
            Obstacle curObs = FormManager.GetInstance().GetPropertiesPanel().currentObstacle;

            if (curObs == null)
            {
                return;
            }
            curObs.SetAsset(a);
            curObs.Name = a.name;
            MapPanel map = FormManager.GetInstance().GetMapPanel();
            map.RefreshObstacle(curObs.Id);
            map.FocusOff();
            map.FocusOnMove(curObs.Id, false);
            FormManager.GetInstance().GetPropertiesPanel().FocusOn(curObs.Id);
            //FormManager.GetInstance().GetElementsPanel().RefreshData();
            FormManager.GetInstance().GetElementsPanel().UpdateName(curObs.Id, curObs.Name);
            FormManager.GetInstance().GetElementsPanel().FocusOn(curObs.Id);
        }

        public void Populate()
        {
        }

        public void SelectAsset(AssetPanel selected)
        {
            //if(currentAsset != null)
            //{
            //    currentAsset.Unselect();
            //}
            //foreach (var panel in assetsPanel)
            //{
            //    if(panel == selected){
            //        currentAsset = panel;
            //        break;
            //    }
            //}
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
