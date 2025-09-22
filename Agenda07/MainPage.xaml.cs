using Agenda07.Models;
using Agenda07.Services;
using System.Threading.Tasks;

namespace Agenda07
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try 
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);
                    

                    if (t != null)
                    {
                        string dados_previsao = "";
                        string dados_descricao = "";
                        string dados_InformacaoExtra = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Nascer do Sol: {t.sunrise} \n " +
                                         $"Por do Sol: {t.sunset} \n" +
                                         $"Temp Máx: {t.temp_max} \n" +
                                         $"Temp Min: {t.temp_min} \n";

                        dados_descricao = $"Descrição: {t.description} \n" ;
                        dados_InformacaoExtra = $"Velocidade do ar: {t.speed} \n" +
                                         $"Visibilidade: {t.visibility}";

                        if (t.description == "Sem conexão com a internet.")
                        {
                            await DisplayAlert("Ops", t.description, "OK");
                        }

                        lbl_res.Text = dados_previsao;
                        lbl_des.Text = dados_descricao;
                        lbl_infExt.Text = dados_InformacaoExtra;

                    }
                    else
                    {
                        lbl_res.Text = "Sem dados de previsão";
                        lbl_des.Text = " ";
                        lbl_infExt.Text = " ";
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha a cidade";
                    lbl_des.Text = " ";
                    lbl_infExt.Text = " ";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }

}
