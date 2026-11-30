using Hades_Map_Editor.Data;
using Hades_Map_Editor.ElementsSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hades_Map_Editor.Managers;
namespace Hades_Map_Editor.Sections
{
    public class ElementsPanel : Panel, IComponent, IDataFeed, Focusable
    {
        ProjectData data;
        public ElementsList listBox;
        public TextBox searchBox;
        public Dictionary<int, int> listBoxIndex;
        public ElementsPanel(ProjectData projectData)
        {
            data = projectData;
            Initialize();
            Populate();
        }
        public void Initialize()
        {
            listBoxIndex = new Dictionary<int, int>();
            Dock = DockStyle.Fill;
            listBox = new ElementsList(data) { Dock=DockStyle.Fill};
            searchBox = new TextBox
            {
                Dock = DockStyle.Top
            };
            searchBox.TextChanged += SearchBox_TextChanged;

            Controls.Add(listBox);
            Controls.Add(searchBox);
        }
        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            RefreshData();
            //ApplyFilter(searchBox.Text);
        }
        public void Populate()
        {
            _ = GetData();
        }

        public void LoadElements()
        {
            List<Obstacle> obstaclesToRead;
            try { obstaclesToRead = FormManager.GetInstance().GetMapPanel().getCanvas().listOfLoadedAssets; } 
            catch (Exception e)
            {
                obstaclesToRead = data.mapThingData.GetActiveObstacles();
            }
            listBox.SuspendLayout();
            foreach (var obstacle in obstaclesToRead)
            {
                if (data.hiddenGroups.Contains(obstacle.GroupNames[0]))
                {
                    continue;
                }
                if (obstacle.Name.IndexOf(searchBox.Text, StringComparison.OrdinalIgnoreCase) >= 0 || obstacle.Id.ToString().IndexOf(searchBox.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBox.listBoxIndex.Add(listBox.Items.Add(obstacle.Id + ":" + obstacle.Name), obstacle);
                }
            }
            listBox.ResumeLayout(true);
        }

        public async Task GetData()
        {
            await Task.Factory.StartNew(() =>
            {
                LoadElements();
            });
        }
        public void UpdateName(int id, string name)
        {
            foreach(KeyValuePair<int, Obstacle> kvp in listBox.listBoxIndex)
            {
                if (kvp.Value.Id == id)
                {
                    listBox.Items[kvp.Key] = id + ":" + name;
                    listBox.Invalidate();
                    break;
                }
            }
        }
        public void RefreshData()
        {
            listBox.BeginUpdate();
            listBox.Items.Clear();
            listBox.listBoxIndex.Clear();
            LoadElements();
            listBox.EndUpdate();
        }

        public void UnFocus()
        {
            listBox.UnFocus();
        }
        public void FocusOn(int id)
        {
            listBox.FocusOn(id);
        }
    }
}
