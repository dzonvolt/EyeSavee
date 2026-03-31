using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EyeSave
{
    /// <summary>
    /// Логика взаимодействия для AgentListPage.xaml
    /// </summary>
    public partial class AgentListPage : Page
    {
        int currentPage = 0;
        const int PAGE_SIZE = 10;
        int pageCount = 0;

        public AgentListPage()
        {
            InitializeComponent();

            List<String> agentTypes = new List<String>();
            agentTypes.Add("Без фильтрации");
            foreach (var agentType in ChirkovGlaskiSaveEntities.GetContext().AgentType) {
                           agentTypes.Add(agentType.Title);
            }
            FilterCB.ItemsSource = agentTypes;
            UpdatecurrentAgent();
            FilterCB.SelectedIndex = 0;
            SortCB.SelectedIndex = 0;
        }

        string NormalPhone(string s)
        {
            return s.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "");
        }

        public void UpdatecurrentAgent()
        {
            var agents = ChirkovGlaskiSaveEntities.GetContext().Agent.ToList();

            if(SearchTB.Text.Length > 0) agents = agents.Where(a => (a.TypeAndName + a.Email + a.Phone).ToLower().Contains(SearchTB.Text.ToLower()) ||
                                                            NormalPhone(a.Phone).Contains(NormalPhone(SearchTB.Text))).ToList();

            if (SortCB.SelectedIndex == 1)
                agents = agents.OrderBy(a => a.TypeAndName).ToList();
            else if (SortCB.SelectedIndex == 2)
                agents = agents.OrderByDescending(a => a.TypeAndName).ToList();
            if (SortCB.SelectedIndex == 3)
                agents = agents.OrderBy(a => a.Discount).ToList();
            else if (SortCB.SelectedIndex == 4)
                agents = agents.OrderByDescending(a => a.Discount).ToList();
            if (SortCB.SelectedIndex == 5)
                agents = agents.OrderBy(a => a.Priority).ToList();
            else if (SortCB.SelectedIndex == 6)
                agents = agents.OrderByDescending(a => a.Priority).ToList();

            if (FilterCB.SelectedIndex >= 1)
                agents = agents.Where(a => a.AgentTypeID == ChirkovGlaskiSaveEntities.GetContext().AgentType.ToList()[FilterCB.SelectedIndex - 1].ID).ToList();


           pageCount = agents.Count / PAGE_SIZE;
           List<Agent> pagedAgents = new List<Agent>();
           for (int index = PAGE_SIZE * currentPage; index < agents.Count && index < ((currentPage * PAGE_SIZE) + PAGE_SIZE); index++)
           {
               pagedAgents.Add(agents[index]);
           }

            
            AgentListView.ItemsSource = pagedAgents;
            AgentListView.Items.Refresh();
            BuildPageList();
        }


        void BuildPageList()
        {
            List<int> pages = new List<int>(pageCount);
            for (int i = 0; i < pageCount; i++)
            {
                pages.Add(i + 1);
            }
            Pages.ItemsSource = pages;
            Pages.SelectedIndex = currentPage;
        }

        void TrySetpage(int index)
        {
            if (index < 0 || index >= pageCount) return;
            currentPage = index;
            Pages.SelectedIndex = currentPage;
            UpdatecurrentAgent();
        }

        private void PrevPageBTN_Click(object sender, RoutedEventArgs e)
        {
            TrySetpage(currentPage - 1);
        }

        private void NextPageBTN_Click(object sender, RoutedEventArgs e)
        {
            TrySetpage(currentPage + 1);
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdatecurrentAgent();
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatecurrentAgent();
        }

        private void FilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatecurrentAgent();
        }

        private void Pages_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TrySetpage(Pages.SelectedIndex);
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e)
        {
            AppData.MainFrame.Navigate(new AddAgentPage(AgentListView.SelectedItem as Agent));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdatecurrentAgent();
        }

        private void AddAgentBtn_Click(object sender, RoutedEventArgs e)
        {
            AppData.MainFrame.Navigate(new AddAgentPage(null));
        }


        private void EditpriorBTN_Click(object sender, RoutedEventArgs e)
        {
            var items = AgentListView.SelectedItems;
            List<Agent> agents = new List<Agent>();
            foreach (Agent agent in items)
            {
                agents.Add(agent);
            }
            AppData.MainFrame.Navigate(new PriorPage(agents));
        }

        private void AgentListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EditpriorBTN.Visibility = AgentListView.SelectedItems.Count > 1 ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
