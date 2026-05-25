using System.Windows;

    
namespace Avaliacao;

public partial class MainWindow : Window
{
    private decimal total;
    private string veiculo;


    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnCalcular_OnClick(object sender, RoutedEventArgs e)

    {

        //verificação 

        if (string.IsNullOrEmpty(txtDistancia.Text) || string.IsNullOrEmpty(txtPeso.Text))
        {

            MessageBox.Show("Preencha todos os campos!");
            return;
        }

        // Converter para número

        decimal distancia, peso;

        if (!decimal.TryParse(txtDistancia.Text, out distancia) || !decimal.TryParse(txtPeso.Text, out peso))
        {
            MessageBox.Show("digite apenas valores!");
            return;
        }

        // Calcular valor da base

        total = distancia * 1.5M + peso * 0.5m;

        // Pegar o veiculo selecionado
        int index = cmbVeiculo.SelectedIndex;

        if (index == 1)
        {
            total += total * 0.20M;
        }
        else if (index == 2)
        {
            total += total * 0.50M;
        }

        // Desconto do cupom
        if (chkCupom.IsChecked == true)
        {
            total -= total * 0.10M;
        }

        // Mostrar resultado
        lblValorTotal.Text = total.ToString("R$");

        btnFinalizar.IsEnabled = true;

    }

    private void btnFinalizar_Click(object sender, RoutedEventArgs e)
    {

        lstHistorico.Items.Add($"Veiculo: {cmbVeiculo.Text} | total: {total.ToString("C")}");
        
    txtDistancia.Text = "";
    txtPeso.Text = "";
    chkCupom.IsChecked = false;
    cmbVeiculo.SelectedIndex = 0;

    lblValorTotal.Text = "R$ 0,00";
    
    btnFinalizar.IsEnabled = false;

    }
    }