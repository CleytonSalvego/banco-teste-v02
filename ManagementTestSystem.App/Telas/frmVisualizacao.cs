using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.PlanoTeste;
using Newtonsoft.Json.Linq;
using OpenTap;
using ScottPlot;
using ScottPlot.Colormaps;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using DateTime = System.DateTime;

namespace ManagementTestSystem.App.Pages.Telas
{
    public partial class frmVisualizacao : Form
    {
        const int MAX_ITEMS = 100;
        private int TEMPO_ATUALIZACAO = 250;

        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
        public List<string> ListaVariaveis { get; set; }
        private System.Timers.Timer _timer;
        private string _variavelSelecionada { get; set; } = "";

        private readonly List<double> _xData = new();
        private readonly List<double> _yData = new();

        readonly FormsPlot FormsPlot1 = new FormsPlot() { Dock = DockStyle.Fill };

        private readonly int _maxPontos = 200;

        private double MockResult = 0;

        //private readonly Dictionary<string, (BufferTempoReal buffer, object plottable)> _series = new();
        private readonly Dictionary<string, (List<double> Xs, List<double> Ys, IPlottable Plottable)> _series = new();
        private int _capacidade = 250; // histórico de pontos

        private System.DateTime? _inicioReferencia = null;

        private List<TestPlanGraficoDTO> dados = new List<TestPlanGraficoDTO>();

        private int _atualizando = 0;

        private double[] _ys = new double[100];
        private int _index = 0;
        private ScottPlot.Plottables.Signal _signal;
        private Dictionary<string, double[]> _buffers = new();
        private Dictionary<string, ScottPlot.Plottables.Signal> _signalPlots = new();

        

        public frmVisualizacao()
        {
            InitializeComponent();
            ConfigurarGrafico();
           
        }

        private void frmVisualizacao_Load(object sender, EventArgs e)
        {
            InitPlot();

            dados.Clear();

            // Carrega tipos de gráfico
            cboTipoGrafico.Items.Clear();
            //cboTipoGrafico.Items.Add("Barras", "Barras");
            cboTipoGrafico.Items.Add("Linha", "Linha");
            //cboTipoGrafico.Items.Add("Pontos", "Pontos");
            cboTipoGrafico.SelectedValue = "Linha";

            foreach (var item in ListaVariaveis)
                checkVariavel.Items.Add(item, false);

            //LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (btnClose.InvokeRequired)
            {
                if (_timer != null && _timer.Enabled)
                    _timer.Stop();
                this.Close();
            }
            else
            {
                if (_timer != null && _timer.Enabled)
                    _timer.Stop();
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (btnBack.InvokeRequired)
            {
                if (_timer != null && _timer.Enabled)
                    _timer.Stop();
                this.Close();
            }
            else
            {
                if (_timer != null && _timer.Enabled)
                    _timer.Stop();
                this.Close();
            }
        }

        public void LoadData()
        {
           //var data = TestPlantExecutionService.GetAllByName(PlanoTesteName);
           // if (data != null && data.Any())
           // {

           //     //grdList.DataSource = data;
           //     //grdList.ColumnAutoResize = true;
           //     //grdList.AllowEdit = InheritableBoolean.False;
           //     //grdList.RetrieveStructure();
           //     //grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
           //     //grdList.DynamicFiltering = true;
           //     //modFunction.FormatGridTestPlanExecutionHistorico(grdList);
           // }
           // else
           // {
           //     MessageBox.Show("Nenhum histórico encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
           //     this.Dispose();
           // }

        }

        private void ConfigurarGrafico()
        {
            // Add the FormsPlot to the panel
            panelGrafico.Controls.Add(FormsPlot1);

            FormsPlot1.Plot.Title("Monitoramento em Tempo Real");
            FormsPlot1.Plot.Axes.Bottom.Label.Text = "Tempo";
            FormsPlot1.Plot.Axes.Left.Label.Text = "Valor";
            FormsPlot1.Plot.ShowLegend();
        }

        private void IniciarTimer()
        {
            //_timer = new System.Timers.Timer(250); // 250ms
            _timer = new System.Timers.Timer(TEMPO_ATUALIZACAO); // 250ms
            _timer.Elapsed += AtualizarGrafico;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private void InitPlot()
        {
            FormsPlot1.Plot.Clear();
            _signal = FormsPlot1.Plot.Add.Signal(_ys, 1);
            _signal.Label = "Tensão";

            FormsPlot1.Plot.Title("Monitoramento em Tempo Real");
            FormsPlot1.Plot.XLabel("Tempo");
            FormsPlot1.Plot.YLabel("Valor");

            FormsPlot1.Refresh();
        }

        private void AtualizarGrafico(object sender, ElapsedEventArgs e)
        {

            try
            {
                var selecionadas = checkVariavel.CheckedItems.Cast<string>().ToList();
                if (!selecionadas.Any())
                    return;

                var novoDadoInserido = false;

                foreach (var variavel in selecionadas)
                {
                    var ultimo = TestPlantExecutionService.ObterUltimoRegistro(variavel);
                    if (ultimo == null) continue;

                    SetUltimoRegistro(ultimo);

                    if (!double.TryParse(ultimo.Result, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                        continue;

                    // Cria buffer se não existir
                    if (!_buffers.ContainsKey(variavel))
                        _buffers[variavel] = new double[MAX_ITEMS];

                    var buffer = _buffers[variavel];

                    // Atualiza buffer como fila deslizante
                    if (_index >= MAX_ITEMS)
                    {
                        for (int i = 1; i < buffer.Length; i++)
                            buffer[i - 1] = buffer[i];
                        buffer[buffer.Length - 1] = valor;
                    }
                    else
                    {
                        buffer[_index % buffer.Length] = valor;
                    }

                    novoDadoInserido = true;

                    // Cria SignalPlot se ainda não existir
                    if (!_signalPlots.ContainsKey(variavel))
                    {
                        var plot = FormsPlot1.Plot.Add.Signal(buffer);
                        plot.Label = variavel;
                        plot.MarkerSize = 6;
                        plot.LineWidth = 1;
                        _signalPlots[variavel] = plot;
                    }
                }

                if (!novoDadoInserido)
                    return;

                _index++;

                // Atualiza o gráfico no thread da UI
                FormsPlot1.BeginInvoke((Action)(() =>
                {
                    foreach (var kvp in _signalPlots)
                    {
                        // Atualiza MaxRenderIndex para desenhar todos os pontos atuais
                        kvp.Value.MaxRenderIndex = Math.Min(_index, MAX_ITEMS);
                    }

                    // Ajusta eixos
                    FormsPlot1.Plot.Axes.AutoScale();
                    double windowSize = 20; // pontos visíveis
                    double paddingDireita = 0.2;
                    double maxX = Math.Min(_index, MAX_ITEMS);
                    FormsPlot1.Plot.Axes.SetLimitsX(maxX - windowSize, maxX + paddingDireita);

                    FormsPlot1.Refresh();
                }));




                //var ultimo = TestPlantExecutionService.ObterUltimoRegistro("Tensao");
                //if (ultimo == null) return;

                //if (!double.TryParse(ultimo.Result, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                //    return;


                //if (_index >= MAX_ITEMS)
                //{
                //    int size = _ys.Length;
                //    for (int i = 1; i < size; i++)
                //    {
                //        _ys[i - 1] = _ys[i];
                //    }
                //    _ys[size - 1] = valor;
                //}
                //else
                //{
                //    // Escreve no buffer circular
                //    _ys[_index % _ys.Length] = valor;
                //    _index++;
                //}


                //FormsPlot1.BeginInvoke((Action)(() =>
                //{
                //    FormsPlot1.Plot.Add.Signal(_ys);
                //    FormsPlot1.Plot.Axes.AutoScaleY();

                //    // Ajusta eixo X para sempre mostrar os últimos N pontos
                //    double windowSize = 20;     // segundos visíveis
                //    double paddingDireita = 0.5; // “folga” à direita
                //    // janela deslizante no X
                //    double maxX = _index;
                //    FormsPlot1.Plot.Axes.SetLimitsX(maxX - windowSize, maxX + paddingDireita);
                //    FormsPlot1.Refresh();

                //}));
            }
            catch (Exception ex)
            {
                OpenTap.Log.Error(null, $"Geração de gráfico encerrado.");
            }
            finally
            {
                if (_timer != null && !_timer.Enabled)
                    _timer.Start();
            }
           
        }

        private void AtualizarGrafico_old2(object sender, ElapsedEventArgs e)
        {
            // evita sobreposição se a execução anterior ainda estiver rodando
            //if (Interlocked.Exchange(ref _atualizando, 1) == 1)
            //    return;

            try
            {
                var tipo = cboTipoGrafico.SelectedValue?.ToString();

                // Pega variáveis selecionadas
                var selecionadas = checkVariavel.CheckedItems.Cast<string>().ToList();
                if (!selecionadas.Any())
                    return;

                // Coleta dados fora da UI thread
                var amostras = new List<(string Var, double X, double Y)>();

                foreach (var variavel in selecionadas)
                {
                    var ultimo = TestPlantExecutionService.ObterUltimoRegistro(variavel);
                    if (ultimo == null)
                        continue;

                    //SetUltimoRegistro(ultimo);

                    if (!double.TryParse(ultimo.Result, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                        continue;

                    DateTime timestamp = ultimo.ExecutionDate;
                    _inicioReferencia ??= timestamp;

                    double xValue = (timestamp - _inicioReferencia.Value).TotalSeconds;
                    amostras.Add((variavel, xValue, valor));
                }

                if (amostras.Count == 0)
                    return;

                // Tudo que mexe no ScottPlot/controles vai para a UI thread
                BeginInvoke((MethodInvoker)(() =>
                {
                    foreach (var (variavel, xValue, valor) in amostras)
                    {
                        // cria série se não existir
                        if (!_series.ContainsKey(variavel))
                        {
                            var xs = new List<double>();
                            var ys = new List<double>();

                            IPlottable plottable;
                            var scatter = FormsPlot1.Plot.Add.Scatter(xs, ys);
                            scatter.Label = variavel;
                            scatter.MarkerSize = 6;
                            scatter.LineWidth = 1;
                            plottable = scatter;

                            _series[variavel] = (xs, ys, plottable);
                        }

                        // adiciona ponto nas MESMAS listas que o plottable usa
                        var (Xs, Ys, _) = _series[variavel];
                        Xs.Add(xValue);
                        Ys.Add(valor);

                        // Reinicia aos 100 pontos (sem Plot.Clear)
                        if (Xs.Count >= MAX_ITEMS)
                        {
                            Xs.RemoveAt(0);
                            Ys.RemoveAt(0);
                        }
                    }

                    // autoscale Y
                    FormsPlot1.Plot.Axes.AutoScaleY();

                    // janela deslizante no X
                    double maxX = _series.Values.SelectMany(s => s.Xs).DefaultIfEmpty(0).Max();
                    double windowSize = 20;     // segundos visíveis
                    double paddingDireita = 0.5; // “folga” à direita
                    FormsPlot1.Plot.Axes.SetLimitsX(maxX - windowSize, maxX + paddingDireita);

                    FormsPlot1.Refresh();
                }));
            }
            finally
            {
                //Interlocked.Exchange(ref _atualizando, 0);
                _timer?.Start();
            }
        }

        private void AtualizarGrafico_old(object sender, ElapsedEventArgs e)
        {

            try
            {

            
            var tipo = cboTipoGrafico.SelectedValue?.ToString();

            // Pega variáveis selecionadas
            var selecionadas = checkVariavel.CheckedItems.Cast<string>().ToList();
            if (!selecionadas.Any()) return;

            foreach (var variavel in selecionadas)
            {
               // MockDate(variavel);
                var ultimo = TestPlantExecutionService.ObterUltimoRegistro(variavel);
                if (ultimo == null)
                    continue;

                SetUltimoRegistro(ultimo);

                // valida conversão
                if (!double.TryParse(ultimo.Result, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                    return; // sai do método se não for possível converter

                DateTime timestamp = ultimo.ExecutionDate;
                if (_inicioReferencia == null)
                    _inicioReferencia = timestamp;

                double xValue = (timestamp - _inicioReferencia.Value).TotalSeconds;

                // Cria série se não existir
                if (!_series.ContainsKey(variavel))
                {
                    var xs = new List<double>();
                    var ys = new List<double>();

                    IPlottable plottable;
                    if (tipo == "Linhas")
                    {
                        var scatter = FormsPlot1.Plot.Add.Scatter(xs, ys);
                        scatter.Label = variavel;
                        plottable = scatter;

                    }
                    else if (tipo == "Barras")
                    {
                        var bars = FormsPlot1.Plot.Add.Bars(xs, ys);
                        bars.Label = variavel;
                        plottable = bars;
                    }
                    else // Pontos
                    {
                        var scatter = FormsPlot1.Plot.Add.Scatter(xs, ys);
                        scatter.Label = variavel;
                        plottable = scatter;
                    }

                    _series[variavel] = (xs, ys, plottable);
                }

                // Adiciona ponto nas listas ligadas ao plottable
                var (Xs, Ys, _) = _series[variavel];
                Xs.Add(xValue);
                Ys.Add(valor);

                    //// Mantém no máximo 250 pontos
                    //if (Xs.Count > MAX_ITEMS)
                    //{
                    //    Xs.RemoveAt(0);
                    //    Ys.RemoveAt(0);
                    //}

                    // Reinicia quando chegar em 100
                    if (Xs.Count >= MAX_ITEMS)
                    {
                        // Limpa gráfico e recria a série
                        FormsPlot1.Plot.Clear();
                        _series.Clear();

                        var xs = new List<double>();
                        var ys = new List<double>();

                        if (tipo == "Linhas")
                        {
                            var scatter = FormsPlot1.Plot.Add.Scatter(xs, ys);
                            scatter.Label = variavel;
                            _series[variavel] = (xs, ys, scatter);
                        }
                        else if (tipo == "Barras")
                        {
                            var bars = FormsPlot1.Plot.Add.Bars(xs, ys);
                            bars.Label = variavel;
                            _series[variavel] = (xs, ys, bars);
                        }
                        else
                        {
                            var scatter = FormsPlot1.Plot.Add.Scatter(xs, ys);
                            scatter.Label = variavel;
                            _series[variavel] = (xs, ys, scatter);
                        }

                        // começa nova contagem
                        Xs = _series[variavel].Xs;
                        Ys = _series[variavel].Ys;

                        Xs.Add(xValue);
                        Ys.Add(valor);
                    }

                }



            FormsPlot1.Plot.Axes.AutoScaleY();
            //FormsPlot1.Plot.Axes.Margins(0.1, 0.1);

            // Ajuste dinâmico do eixo X (exibe últimos 30 segundos, por exemplo)
            double maxX = _series.Values
                .SelectMany(s => s.Xs)
                .DefaultIfEmpty(0)
                .Max();

            double windowSize = 20; // segundos visíveis
            double paddingDireita = 0.5;

            FormsPlot1.Plot.Axes.SetLimitsX(maxX - windowSize, maxX + paddingDireita);
            Invoke(new Action(RenderizarGrafico));

            }
            catch (Exception ex)
            {
                OpenTap.Log.Error(null, $"Erro ao atualizar gráfico: {ex.Message}");
                FormsPlot1.Plot.Clear();
                FormsPlot1.Plot.Title("Monitoramento em Tempo Real");
                FormsPlot1.Plot.Axes.Bottom.Label.Text = "Tempo";
                FormsPlot1.Plot.Axes.Left.Label.Text = "Valor";
                FormsPlot1.Plot.ShowLegend();
                FormsPlot1.Update();
                FormsPlot1.Refresh();
            }

        }

        private void AtualizarGrid()
        {
            //var list = dados as System.Collections.IEnumerable;
            try
            {
                if (dados != null && dados.Cast<TestPlanGraficoDTO>().Any())
                {
                    var bindingList = new BindingList<TestPlanGraficoDTO>(dados.ToList());
                    grdList.DataSource = bindingList;
                    grdList.ColumnAutoResize = true;
                    grdList.AllowEdit = InheritableBoolean.False;
                    grdList.RetrieveStructure();
                    grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
                    grdList.DynamicFiltering = true;
                    if (grdList.RecordCount > 0)
                        grdList.MoveLast();

                    modFunction.FormatGridVisualizacaoGrafico(grdList);
                }
                else
                {
                    MessageBox.Show("Nenhum histórico encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Dispose();
                }
            }
            catch (Exception ex)
            {
                OpenTap.Log.Error(null, $"Erro ao atualizar grid: {ex.Message}");
            }
           
        }

        private void SetUltimoRegistro(TestPlanDTO testPlanDTO)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((MethodInvoker)(() => {
                    var item = $"{testPlanDTO.ExecutionDate.ToString("dd/MM/yyyy HH:mm:ss")} " +
                                             $"{testPlanDTO.Name}: " +
                                             $"{testPlanDTO.Result}";


                    if (dados.Count > MAX_ITEMS)
                    {
                        if (_timer != null && _timer.Enabled)
                            _timer.Stop();

                        dados.Clear();
                        grdList.DataSource = null;
                        grdList.RetrieveStructure();
                        grdList.Refresh();
                        grdList.Update();
                        _timer.Start();
                    }
                        

                    dados.Add(new TestPlanGraficoDTO() { Description = item, ExecutionDate = testPlanDTO.ExecutionDate});
                    AtualizarGrid();
                }));
            }
            else
            {
                var item = $"{testPlanDTO.ExecutionDate.ToString("dd/MM/yyyy HH:mm:ss")} " +
                                             $"{testPlanDTO.Name}: " +
                                             $"{testPlanDTO.Result}";

                if (dados.Count > MAX_ITEMS)
                {
                    if (_timer != null && _timer.Enabled)
                        _timer.Stop();

                    dados.Clear();
                    grdList.DataSource = null;
                    grdList.RetrieveStructure();
                    grdList.Refresh();
                    grdList.Update();
                    _timer.Start();
                }

                dados.Add(new TestPlanGraficoDTO() { Description = item, ExecutionDate = testPlanDTO.ExecutionDate });
                AtualizarGrid();
            }

           

        }

        private void AtualizarGraficobuffer(object sender, ElapsedEventArgs e)
        {
            //_capacidade += 1;

            //var tipo = cboTipoGrafico.SelectedValue?.ToString();

            //// Pega variáveis selecionadas
            //var selecionadas = checkVariavel.CheckedItems.Cast<string>().ToList();
            //if (!selecionadas.Any()) return;

            //foreach (var variavel in selecionadas)
            //{
            //    MockDate(variavel);
            //    var ultimo = TestPlantExecutionService.ObterUltimoRegistro(variavel);
            //    if (ultimo != null)
            //    {
            //        // valida conversão
            //        if (!double.TryParse(ultimo.Result, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
            //            return; // sai do método se não for possível converter

            //        DateTime timestamp = ultimo.ExecutionDate; // ajuste para seu campo real

            //        if (_inicioReferencia == null)
            //            _inicioReferencia = timestamp;

            //        if (!_series.ContainsKey(variavel))
            //        {
            //            var buffer = new BufferTempoReal(_capacidade);
            //            object plotObj;

            //            if (tipo == "Linhas")
            //            {
            //                var sig = FormsPlot1.Plot.Add.Signal(buffer.ValoresInternos);
            //                sig.Label = variavel;
            //                plotObj = sig;
            //            }
            //            else if (tipo == "Barras")
            //            {
            //                var bar = FormsPlot1.Plot.Add.Bars(
            //                    positions: Enumerable.Range(0, _capacidade).Select(i => (double)i).ToArray(),
            //                    values: buffer.ValoresInternos);
            //                bar.Label = variavel;
            //                plotObj = bar;
            //            }
            //            else // Pontos
            //            {
            //                var scatter = FormsPlot1.Plot.Add.Scatter(
            //                    xs: Enumerable.Range(0, _capacidade).Select(i => (double)i).ToArray(),
            //                    ys: buffer.ValoresInternos);
            //                scatter.Label = variavel;
            //                plotObj = scatter;
            //            }

            //            _series[variavel] = (buffer, plotObj);
            //        }

            //        var (buf, plot) = _series[variavel];
            //        buf.Adicionar(valor, ultimo.ExecutionDate, (DateTime)_inicioReferencia);
            //    }
            //}

            //// Ajuste automático do Y
            //FormsPlot1.Plot.Axes.AutoScaleY();
            //FormsPlot1.Plot.Axes.AutoScaleX();

            ////// Ajuste do X para acompanhar últimos pontos
            ////double ultimoX = _series.Values.Max(s => s.buffer.GetTemposSegundos.LastOrDefault()); // sampleRate = 4
            ////double janelaSegundos = 5; // mostra últimos 10 segundos
            ////FormsPlot1.Plot.Axes.SetLimitsX(ultimoX - janelaSegundos, ultimoX + janelaSegundos);

            //Invoke(new Action(RenderizarGrafico));

        }

        private void RenderizarGrafico()
        {
            FormsPlot1.Refresh();

            //FormsPlot1.Plot.Clear();

            //foreach (var kv in _dados)
            //{
            //    var nome = kv.Key;
            //    var (x, y) = kv.Value;

            //    if (cboTipoGrafico.SelectedValue == "Linha")
            //    {
            //        var scatter = FormsPlot1.Plot.Add.Scatter(x, y);
            //        scatter.Label = nome;
            //    }
            //    else if (cboTipoGrafico.SelectedValue == "Barras")
            //    {
            //        var bars = FormsPlot1.Plot.Add.Bars(x, y);
            //        bars.Label = nome;
            //    }
            //    else if (cboTipoGrafico.SelectedValue == "Pontos")
            //    {
            //        var scatterPoints = FormsPlot1.Plot.Add.Scatter(x, y);
            //        scatterPoints.Label = nome;
            //        scatterPoints.LineWidth = 0;
            //        scatterPoints.MarkerSize = 5;
            //    }
            //}

            //FormsPlot1.Plot.ShowLegend();
            //FormsPlot1.Refresh();
        }

        private void ObtemDados(string variavel)
        {
            var ultimo = TestPlantExecutionService.ObterUltimoRegistro(variavel);
            if (ultimo != null)
            {
                try
                {
                    _xData.Add(ultimo.ExecutionDate.ToOADate());
                    _yData.Add(Convert.ToDouble(ultimo.Result));

                    if (_xData.Count > 200) // mantém só os últimos 200 pontos
                    {
                        _xData.RemoveAt(0);
                        _yData.RemoveAt(0);
                    }

                    Invoke(new Action(() =>
                    {
                        FormsPlot1.Plot.Add.Scatter(_xData.ToArray(), _yData.ToArray());
                        FormsPlot1.Refresh();
                    }));
                }
                catch (Exception)
                {
                    OpenTap.Log.Error(null, $"Erro ao converter o dado: {ultimo} para double.");
                }

            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            IniciarTimer();
        }


        private async void MockDate(string variavel)
        {
            if(MockResult >100)
            {
                MockResult = 0;
            }
            else
            {
                MockResult += 5;
            }

            var input = new TestPlanDTO()
            {
                PlanTestName = "Teste Editar",
                StepName = variavel,
                Name = variavel,
                Order = 1,
                Type = "Comando",
                Description = "Teste",
                Status = Verdict.Pass.ToString(),
                Result = MockResult.ToString(),
                ExecutionDate = DateTime.Now,
            };

            TestPlantExecutionService.Insert(input);
        }

        private void checkVariavel_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cboTipoGrafico_SelectedIndexChanged(object sender, EventArgs e)
        {

            //if (_timer != null && _timer.Enabled)
            //    _timer.Stop();

            var tipo = cboTipoGrafico.SelectedItem?.ToString();
            FormsPlot1.Plot.Clear();

            _series.Clear();

            FormsPlot1.Refresh();
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            if (_timer != null && _timer.Enabled)
                _timer.Stop();
        }

        private void frmVisualizacao_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_timer != null && _timer.Enabled)
                _timer.Stop();
            this.Dispose();
        }
    }


    public class BufferTempoReal
    {
        private readonly int capacidade;
        private readonly double[] valores;
        private int indice = 0;
        private bool cheio = false;
        private double[] TemposSegundos;

        public BufferTempoReal(int capacidade)
        {
            valores = new double[capacidade];
            TemposSegundos = new double[capacidade];
            this.capacidade = capacidade;
        }

        public void Adicionar(double valor, DateTime timeStamp, DateTime inicioReferencia)
        {
            double tempoSegundos = (timeStamp - inicioReferencia).TotalSeconds;

            TemposSegundos[indice] = tempoSegundos;
            valores[indice] = valor;
            indice = (indice + 1);
            cheio = false;
        }

        public void AdicionarBuffer(double valor, DateTime timeStamp, DateTime inicioReferencia)
        {
            double tempoSegundos = (timeStamp - inicioReferencia).TotalSeconds;

            TemposSegundos[indice] = tempoSegundos;
            valores[indice] = valor;
            indice = (indice + 1) % valores.Length;
            if (indice == 0) cheio = true;
        }

        public double[] ObterArray()
        {
            if (!cheio)
                return valores.Take(indice).ToArray();

            // reorganiza para manter ordem cronológica
            return valores.Skip(indice).Concat(valores.Take(indice)).ToArray();
        }

        public double[] ValoresInternos => valores; // usado pelo SignalPlot
        public double[] GetTemposSegundos => GetValoresOrdenados(TemposSegundos);

        private double[] GetValoresOrdenados(double[] array)
        {
            if (!cheio)
            {
                // Buffer ainda não está cheio, retorna só a parte usada
                double[] result = new double[indice];
                Array.Copy(array, result, indice);
                return result;
            }
            else
            {
                // Buffer cheio, retorna os dados reorganizados para ordem correta
                double[] result = new double[capacidade];
                int tailLength = capacidade - indice;
                // Copia do _posicaoAtual até o fim para o início do resultado
                Array.Copy(array, indice, result, 0, tailLength);
                // Copia do início até _posicaoAtual para o final do resultado
                Array.Copy(array, 0, result, tailLength, indice);
                return result;
            }
        }
    }
}
