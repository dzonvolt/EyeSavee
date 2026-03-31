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
    /// Логика взаимодействия для PriorPage.xaml
    /// </summary>
    public partial class PriorPage : Page
    {

        List<Agent> currentAgents = null;
        public PriorPage(List<Agent> agents)
        {
            InitializeComponent();
            currentAgents = agents;
            InfoTB.Text = "Изменить приоритет у агентов: " + currentAgents.Count;
            PriorityTB.Text = currentAgents.First().Priority.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int value;
                if (!int.TryParse(PriorityTB.Text, out value))
                {
                    MessageBox.Show("приоритет должен быть полож. числом");
                    return;
                }
                foreach (Agent agent in currentAgents)
                {
                    agent.Priority = value;
                }

                ChirkovGlaskiSaveEntities.GetContext().SaveChanges();
                MessageBox.Show("информация обновлена");
                AppData.MainFrame.GoBack();

            } catch (Exception err){
                MessageBox.Show("произошла ошибка: " + err.Message);
            }
        }
    }
}
