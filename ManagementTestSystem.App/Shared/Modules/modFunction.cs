using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using ManagementTestSystem.App.Properties;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using ManagementTestSystem.Infra.Contexts;
using ManagementTestSystem.Infra.Repositories;
using ManagementTestSystem.Service.Interface;
using ScottPlot.MultiplotLayouts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ManagementTestSystem.App.Shared.Modules
{
    public static class modFunction
    {
        public static void AddControl(Panel panelMain, UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            if (!panelMain.Controls.Contains(userControl))
                panelMain.Controls.Add(userControl);

            userControl.BringToFront();
        }

        public static void AddControlFormSettings(Panel panelMain, Form userControl)
        {
            //userControl.Dock = DockStyle.Fill;
            //if (!panelMain.Controls.Contains(userControl))
            //    panelMain.Form.Add(userControl);

            //userControl.BringToFront();
        }

        public static void RemoveControl(Panel panel, UserControl userControl)
        {
            if (panel.Controls.Contains(userControl))
                panel.Controls.Remove(userControl);
        }

        public static DataSet ToDataSet<T>(this IList<T> list)
        {

            Type elementType = typeof(T);
            DataSet ds = new DataSet();
            DataTable t = new DataTable();
            ds.Tables.Add(t);

            //add a column to table for each public property on T
            foreach (var propInfo in elementType.GetProperties())
            {
                if (!propInfo.PropertyType.Name.Contains("Nullable"))
                    t.Columns.Add(propInfo.Name, propInfo.PropertyType);
            }

            //go through each property on T and add each value to the table
            foreach (T item in list)
            {
                DataRow row = t.NewRow();
                foreach (var propInfo in elementType.GetProperties())
                {
                    if (!propInfo.PropertyType.Name.Contains("Nullable"))
                        row[propInfo.Name] = propInfo.GetValue(item, null);
                }

                //This line was missing:
                t.Rows.Add(row);
            }
            return ds;
        }

        public static void FormatGrid(GridEX grid, string column, bool visible)
        {
            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key == column) item.Visible = visible;
            }
        }

        public static void FormatGridTestPlanExecution(GridEX grid, List<TestPlanAddStepGridModel> etapas)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");
            var delete = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\delete4.png");
            var settings = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\settings.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id") || item.Key == "Name" || item.Key.Contains("OrderParent") || item.Key.Contains("TypeStep") || item.Key.Contains("Count")) item.Visible = false;
                if (item.Key == "Order") { item.Caption = "Ordem"; item.Width = 50; item.FormatString = "#.##"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                if (item.Key == "StepName") { item.Caption = "Nome"; item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                if (item.Key == "Type") { item.Caption = "Tipo"; item.Width = 70; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                if (item.Key == "Duration") { item.Caption = "Duração"; item.Width = 50; item.FormatString = "00:00:00"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                if (item.Key == "Delay") { item.Width = 60; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                if (item.Key == "Description") { item.Caption = "Descrição"; item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                if (item.Key == "Variavel")
                {
                    item.Caption = "Variável";
                    item.Width = 100;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.EditType = EditType.NoEdit;
                }
                if (item.Key == "Status")
                {
                    item.Caption = "Status";
                    item.Width = 100;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.EditType = EditType.NoEdit;
                }
                if (item.Key == "Result")
                {
                    item.Caption = "Resultado";
                    item.Width = 100;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.EditType = EditType.NoEdit;
                }

                if (item.Key.Contains("Image") || item.Key.Contains("Delete") || item.Key.Contains("Settings")) 
                {
                    item.EditType = EditType.NoEdit;
                    item.Caption = "";
                    item.Width = 20; 
                    item.LeftMargin = 4;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; 
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };
                if (item.Key.Contains("Image")) { item.Image = image; item.Visible = false; }
                if (item.Key.Contains("Delete")) item.Image = delete;
                if (item.Key.Contains("Settings")) item.Image = settings;
                if (item.Key.Contains("IsUpdate")) item.Visible = false;

                if (item.Key.Contains("ResultadoEsperado")) item.Visible = false;
                if (item.Key.Contains("ComparacaoVerdadeira")) item.Visible = false;
                if (item.Key.Contains("ComparacaoFalsa")) item.Visible = false;
                if (item.Key.Contains("LocalScript")) item.Visible = false;
                if (item.Key.Contains("ArgumentosScript")) item.Visible = false;
                if (item.Key.Contains("Executavel")) item.Visible = false;

            }

            FormatGridTestPlanExecutionChild(grid, etapas);
            FormatGridTestPlanExecutionNeto(grid, etapas);

           


            grid.Update();
            grid.Refresh();

            GridEXSortKey sortKey;
            GridEXColumn column;
            grid.RootTable.SortKeys.Clear();
            column = grid.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grid.RootTable.SortKeys.Add(sortKey);
        }

        public static void FormatGridTestPlanExecutionChild(GridEX grid, List<TestPlanAddStepGridModel> etapas)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");
            var delete = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\delete4.png");
            var settings = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\settings.png");

            // Percorre todas as linhas da tabela principal (RootTable)
            foreach (GridEXRow rowPai in grid.GetRows())
            {
                if (rowPai.RowType != RowType.Record)
                    continue;

                // Exemplo: acessar valores das colunas da linha pai
                foreach (GridEXColumn colPai in grid.RootTable.Columns)
                {
                    var valorPai = rowPai.Cells[colPai.Key].Value;
                    // Faça o que desejar com valorPai
                    // Exemplo: Console.WriteLine($"Pai: {colPai.Key} = {valorPai}");
                }

                // Percorre todas as linhas filhas (ChildTables) da linha pai
                foreach (GridEXRow rowFilha in rowPai.GetChildRows())
                {
                    // Exemplo: acessar valores das colunas da linha filha
                    foreach (GridEXColumn item in rowFilha.Table.Columns)
                    {
                        if(rowFilha.Cells["OrderParent"].Value != null &&
                           (decimal)rowFilha.Cells["OrderParent"].Value > 0 &&
                           (decimal)rowPai.Cells["Order"].Value == (decimal)rowFilha.Cells["OrderParent"].Value)
                        {
                            rowFilha.BeginEdit();
                            var OrderAntiga = (decimal)rowFilha.Cells["Order"].Value;
                            //rowFilha.Cells["Order"].Value = (decimal)rowFilha.Cells["OrderParent"].Value + (0.1m * (rowFilha.RowIndex + 1));
                            decimal OrderNova = (decimal)rowFilha.Cells["OrderParent"].Value + (0.1m * (rowFilha.RowIndex + 1));
                            rowFilha.Cells["Order"].Value = OrderNova.ToString();
                            rowFilha.EndEdit();

                            //Atualiza a lista
                            var gridItem = etapas.Where(x => x.Order == OrderAntiga).FirstOrDefault();
                            if(gridItem != null)
                            {
                                gridItem.Order = OrderNova;
                            }

                        }

                        if (item.Key.Contains("Id") || item.Key == "Name" || item.Key.Contains("OrderParent") || item.Key.Contains("TypeStep") || item.Key.Contains("Count")) item.Visible = false;
                        if (item.Key == "Order") { item.Caption = "Ordem"; item.Width = 50; item.FormatString = "#.##"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit;}
                        if (item.Key == "StepName") { item.Caption = "Nome"; item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                        if (item.Key == "Type") { item.Caption = "Tipo"; item.Width = 70; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                        if (item.Key == "Duration") { item.Caption = "Duração"; item.Width = 50; item.FormatString = "00:00:00"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                        if (item.Key == "Delay") { item.Width = 60; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                        if (item.Key == "Description") { item.Caption = "Descrição"; item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                        if (item.Key == "Variavel")
                        {
                            item.Caption = "Variável";
                            item.Width = 100;
                            item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.EditType = EditType.NoEdit;
                        }
                        if (item.Key == "Status")
                        {
                            item.Caption = "Status";
                            item.Width = 100;
                            item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.EditType = EditType.NoEdit;
                        }
                        if (item.Key == "Result")
                        {
                            item.Caption = "Resultado";
                            item.Width = 100;
                            item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.EditType = EditType.NoEdit;
                        }

                        if (item.Key.Contains("Image") || item.Key.Contains("Delete") || item.Key.Contains("Settings"))
                        {
                            item.EditType = EditType.NoEdit;
                            item.Caption = "";
                            item.Width = 20;
                            item.LeftMargin = 4;
                            item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                        }
                        ;
                        if (item.Key.Contains("Image")) { item.Visible = false; }
                        if (item.Key.Contains("Delete")) item.Image = delete;
                        if (item.Key.Contains("Settings")) item.Image = settings;
                        if (item.Key.Contains("IsUpdate")) item.Visible = false;

                        if (item.Key.Contains("ResultadoEsperado")) item.Visible = false;
                        if (item.Key.Contains("ComparacaoVerdadeira")) item.Visible = false;
                        if (item.Key.Contains("ComparacaoFalsa")) item.Visible = false;
                        if (item.Key.Contains("LocalScript")) item.Visible = false;
                        if (item.Key.Contains("ArgumentosScript")) item.Visible = false;
                        if (item.Key.Contains("Executavel")) item.Visible = false;
                    }

                    //// Se houver mais níveis de hierarquia, pode repetir o processo:
                    //foreach (GridEXRow rowNeta in rowFilha.GetChildRows())
                    //{
                    //    foreach (GridEXColumn colNeta in rowNeta.Table.Columns)
                    //    {
                    //        var valorNeta = rowNeta.Cells[colNeta.Key].Value;
                    //        // Faça o que desejar com valorNeta
                    //        // Exemplo: Console.WriteLine($"Neta: {colNeta.Key} = {valorNeta}");
                    //    }
                    //}
                }
            }
        }

        public static void FormatGridTestPlanExecutionNeto(GridEX grid, List<TestPlanAddStepGridModel> etapas)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");
            var delete = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\delete4.png");
            var settings = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\settings.png");

            // Percorre todas as linhas da tabela principal (RootTable)
            foreach (GridEXRow rowPai in grid.GetRows())
            {
                if (rowPai.RowType != RowType.Record)
                    continue;

                // Percorre todas as linhas filhas (ChildTables) da linha pai
                foreach (GridEXRow rowFilha in rowPai.GetChildRows())
                {
                    if (rowFilha.RowType != RowType.Record)
                        continue;

                    // Se houver mais níveis de hierarquia, pode repetir o processo:
                    foreach (GridEXRow rowNeta in rowFilha.GetChildRows())
                    {
                        if (rowNeta.RowType != RowType.Record)
                            continue;

                        foreach (GridEXColumn item in rowNeta.Table.Columns)
                        {
                            if (rowNeta.Cells["OrderParent"].Value != null &&
                                (decimal)rowNeta.Cells["OrderParent"].Value > 0 &&
                                (decimal)rowFilha.Cells["Order"].Value == (decimal)rowNeta.Cells["OrderParent"].Value)
                                                    {
                                rowNeta.BeginEdit();
                                var OrderAntiga = (decimal)rowNeta.Cells["Order"].Value;
                                //rowFilha.Cells["Order"].Value = (decimal)rowFilha.Cells["OrderParent"].Value + (0.1m * (rowFilha.RowIndex + 1));
                                decimal OrderNova = (decimal)rowNeta.Cells["OrderParent"].Value + (0.01m * (rowNeta.RowIndex + 1));
                                rowNeta.Cells["Order"].Value = OrderNova.ToString();
                                rowNeta.EndEdit();

                                //Atualiza a lista
                                var gridItem = etapas.Where(x => x.Order == OrderAntiga).FirstOrDefault();
                                if (gridItem != null)
                                {
                                    gridItem.Order = OrderNova;
                                }

                            }

                            if (item.Key.Contains("Id") || item.Key == "Name" || item.Key.Contains("OrderParent") || item.Key.Contains("TypeStep") || item.Key.Contains("Count")) item.Visible = false;
                            if (item.Key == "Order"){ item.Caption = "Ordem"; item.Width = 50; item.FormatString = "#.##"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit;}
                            if (item.Key == "StepName") { item.Caption = "Nome"; item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                            if (item.Key == "Type") { item.Caption = "Tipo"; item.Width = 70; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                            if (item.Key == "Duration") { item.Caption = "Duração"; item.Width = 50; item.FormatString = "00:00:00"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                            if (item.Key == "Delay") { item.Width = 60; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.NoEdit; }
                            if (item.Key == "Description") { item.Caption = "Descrição"; item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.NoEdit; }
                            if (item.Key == "Variavel")
                            {
                                item.Caption = "Variável";
                                item.Width = 100;
                                item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.EditType = EditType.NoEdit;
                            }
                            if (item.Key == "Status")
                            {
                                item.Caption = "Status";
                                item.Width = 100;
                                item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.EditType = EditType.NoEdit;
                            }
                            if (item.Key == "Result")
                            {
                                item.Caption = "Resultado";
                                item.Width = 100;
                                item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.EditType = EditType.NoEdit;
                            }

                            if (item.Key.Contains("Image") || item.Key.Contains("Delete") || item.Key.Contains("Settings"))
                            {
                                item.EditType = EditType.NoEdit;
                                item.Caption = "";
                                item.Width = 20;
                                item.LeftMargin = 4;
                                item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                                item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                            }
    ;
                            if (item.Key.Contains("Image")) { item.Visible = false; }
                            if (item.Key.Contains("Delete")) item.Image = delete;
                            if (item.Key.Contains("Settings")) item.Image = settings;
                            if (item.Key.Contains("IsUpdate")) item.Visible = false;

                            if (item.Key.Contains("ResultadoEsperado")) item.Visible = false;
                            if (item.Key.Contains("ComparacaoVerdadeira")) item.Visible = false;
                            if (item.Key.Contains("ComparacaoFalsa")) item.Visible = false;
                            if (item.Key.Contains("LocalScript")) item.Visible = false;
                            if (item.Key.Contains("ArgumentosScript")) item.Visible = false;
                            if (item.Key.Contains("Executavel")) item.Visible = false;
                        }
                    }
                }
            }
        }


        public static void FormatGridTestPlanExecutionHistorico(GridEX grid)
        {
            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id")) item.Visible = false;
                if(item.Key == "PlanTestName") { item.Caption = "Plano Teste"; item.Width = 150; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.TextBox; }
                if (item.Key == "StepName") { item.Caption = "Etapa"; item.Width = 150; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.TextBox; }
                if (item.Key == "Name") { item.Caption = "Nome"; item.Width = 150; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.TextBox; }
                if (item.Key == "Order") { item.Caption = "Ordem"; item.Width = 40; item.FormatString = "#.##"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.TextBox; }
                if (item.Key == "Type") { item.Caption = "Tipo"; item.Width = 50; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.EditType = EditType.TextBox; }
                if (item.Key == "Description") { item.Caption = "Descrição"; item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.TextBox; }
                if (item.Key == "Status")
                {
                    item.Caption = "Status";
                    item.Width = 80;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.EditType = EditType.TextBox;
                }
                if (item.Key == "Result")
                {
                    item.Caption = "Resultado";
                    item.Width = 80;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.EditType = EditType.TextBox;
                }
                if (item.Key == "ExecutionDate") { 
                    item.Caption = "Execução"; 
                    item.Width = 150;
                    item.FormatString = "dd/MM/yyyy HH:mm:ss";
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; 
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; 
                    item.EditType = EditType.TextBox; }
                }

            grid.Update();
            grid.Refresh();

            GridEXSortKey sortKey;
            GridEXColumn column;
            grid.RootTable.SortKeys.Clear();
            column = grid.RootTable.Columns["ExecutionDate"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Descending);
            grid.RootTable.SortKeys.Add(sortKey);
        }

        public static void FormatGridVisualizacaoGrafico(GridEX grid)
        {
            if (grid.RootTable == null)
                return;

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("ExecutionDate")) item.Visible = false;
                if (item.Key == "Description") { item.Caption = "Dados"; item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.EditType = EditType.TextBox; }
            }

            grid.Update();
            grid.Refresh();

            GridEXSortKey sortKey;
            GridEXColumn column;
            grid.RootTable.SortKeys.Clear();
            column = grid.RootTable.Columns["ExecutionDate"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Descending);
            grid.RootTable.SortKeys.Add(sortKey);
        }

        public static void FormatGridDutList(GridEX grid)
        {
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id")) item.Visible = false;
                if (item.Key == "x") { item.Width = 20; item.ActAsSelector = true; item.EditType = EditType.CheckBox; item.ColumnType = ColumnType.CheckBox; };
                if (item.Key == "Name") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Identifier") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Description") { item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; }
                if (item.Key == "Protocol") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Interface") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "CreatedAt") { item.Caption = "Create Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "UpdatedAt") { item.Caption = "Update Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Image")
                {
                    item.Caption = "";
                    item.Width = 20;
                    item.Image = image;
                    item.LeftMargin = 6;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };

            }

            grid.Update();
            grid.Refresh();
        }

        public static void FormatGridInstrumentList(GridEX grid)
        {
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id")) item.Visible = false;
                if (item.Key == "x") { item.Width = 20; item.ActAsSelector = true; item.EditType = EditType.CheckBox; item.ColumnType = ColumnType.CheckBox; };
                if (item.Key == "Name") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Identifier") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Description") { item.Width = 250; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; }
                if (item.Key == "Protocol") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Interface") { item.Width = 100; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "CreatedAt") { item.Caption = "Create Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "UpdatedAt") { item.Caption = "Update Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Image")
                {
                    item.Caption = "";
                    item.Width = 20;
                    item.Image = image;
                    item.LeftMargin = 6;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };

            }

            grid.Update();
            grid.Refresh();
        }

        public static void FormatGridInstrumentCommandCreate(GridEX grid)
        {
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id")) item.Visible = false;
                if (item.Key == "x") { item.Width = 20; item.ActAsSelector = true; item.EditType = EditType.CheckBox; item.ColumnType = ColumnType.CheckBox; };
                if (item.Key == "Description") { item.Width = 200; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Interface") { item.Width = 150; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Command") { item.Width = 350; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; }
                if (item.Key == "CreatedAt") { item.Caption = "Create Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "UpdatedAt") { item.Caption = "Update Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Image")
                {
                    item.Caption = "";
                    item.Width = 20;
                    item.Image = image;
                    item.LeftMargin = 6;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };

            }

            grid.Update();
            grid.Refresh();
        }

        public static void FormatGridInterfaceList(GridEX grid)
        {
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key.Contains("Id")) item.Visible = false;
                if (item.Key == "x") { item.Width = 20; item.ActAsSelector = true; item.EditType = EditType.CheckBox; item.ColumnType = ColumnType.CheckBox; };
                if (item.Key == "Code") { item.Width = 150; item.FilterRowComparison = ConditionOperator.Contains; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Near; }
                if (item.Key == "Identifier") { item.Width = 100; item.FilterRowComparison = ConditionOperator.Contains; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "InputOutputType") { item.Caption = "Type"; item.FilterRowComparison = ConditionOperator.Contains; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Module") { item.Width = 80; item.FilterRowComparison = ConditionOperator.Contains; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "BaudRate") { item.Caption = "Baud Rate"; item.Width = 80; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Power") { item.Width = 80; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Voltage") { item.Caption = "Voltage (V)"; item.Width = 80; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "Current") { item.Caption = "Current (A)"; item.Width = 80; item.FormatString = "#,#0"; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "CreatedAt") { item.Caption = "Create Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }
                if (item.Key == "UpdatedAt") { item.Caption = "Update Date"; item.Width = 80; item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center; item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center; }

                if (item.Key == "Image")
                {
                    item.Caption = "";
                    item.Width = 20;
                    item.Image = image;
                    item.LeftMargin = 6;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };

            }

            grid.Update();
            grid.Refresh();
        }

        public static void SetImageGridTestPlanExecution(GridEX grid, string imageName)
        {
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\{imageName}.png");

            foreach (GridEXColumn item in grid.RootTable.Columns)
            {
                if (item.Key == "Image")
                {
                    item.Caption = "";
                    item.Width = 20;
                    item.Image = image;
                    item.LeftMargin = 6;
                    item.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.HeaderLineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                    item.LineAlignment = Janus.Windows.GridEX.TextAlignment.Center;
                };

            }

            grid.Update();
            grid.Refresh();
        }

        public static void LoadComboProtocol(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("Private",0);
            comboBox.Items.Add("SCPI", 1);
        }

        public static void LoadComboInterface(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("CANFD", 0);
            comboBox.Items.Add("ETHERNET", 1);
            comboBox.Items.Add("RS232", 2);
            comboBox.Items.Add("USB", 3);

        }

        public static void LoadComboInputOutputType(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("DIGITAL_OUTPUT", 0);
            comboBox.Items.Add("DIGITAL_INPUT", 1);
            comboBox.Items.Add("ANALOG_OUTPUT", 2);
            comboBox.Items.Add("ANALOG_INPUT", 3);
            comboBox.Items.Add("FONT", 4);

        }

        public static void LoadComboModule(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("RELAY", 0);
            comboBox.Items.Add("SOLID_STATE_RELAY", 1);
            comboBox.Items.Add("INDUSTRIAL_INPUT", 2);
            comboBox.Items.Add("INPUT_VOLTAGE", 3);
            comboBox.Items.Add("POWER_INPUT", 4);

        }

        public static void LoadComboInstrumentCommand(UIComboBox comboBox, List<InstrumentModel> instruments)
        {
            comboBox.Items.Clear();

            if (!instruments.Any()) return;
            foreach (InstrumentModel item in instruments)
            {
                var instrument = item.Instrument.Name;

                if (item.InstrumentCommands.Any())
                {
                    foreach (var command in item.InstrumentCommands)
                    {
                        comboBox.Items.Add($"{instrument} - {command.Description}",command.Id.ToString());
                    }
                }
            }

        }

        public static void LoadComboConditional(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("IF",ConditionalTestPlanEnum.IF);
            comboBox.Items.Add("Dialog", ConditionalTestPlanEnum.Dialog);

        }

        public static void LoadComboConditionalResponse(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("YES/NO", ConditionalTestPlanResponseEnum.YESNO);
            comboBox.Items.Add("OK/CANCEL", ConditionalTestPlanResponseEnum.OKCANCEL);

        }

        public static void LoadComboCaracterFinal(UIComboBox comboBox)
        {
            comboBox.Items.Clear();
            comboBox.Items.Add("Line Feed: \\n", "\\n");
            comboBox.Items.Add("Carriage Return: \\r", "\\r");

        }

        public static void LoadComboConditionalTypeResponse(UIComboBox comboBox)
        {
            


            comboBox.Items.Clear();
            comboBox.Items.Add("YES/NO", ConditionalTestPlanResponseEnum.YESNO);
            comboBox.Items.Add("OK/CANCEL", ConditionalTestPlanResponseEnum.OKCANCEL);

        }

        public static void LoadComboEnum<T>(UIComboBox comboBox) where T : Enum
        {
            //x => ((int)x, x.ToString())

            comboBox.Items.Clear();
            var enumValues = Enum.GetValues(typeof(T)).Cast<T>().Select(x => new { Value = Convert.ToUInt16(x), Name = x.ToString() });
            if (!enumValues.Any()) return;

            foreach (var item in enumValues)
            {
                comboBox.Items.Add(item.Name, item.Value);
            }
        }

        public static void LoadComboStepsGrid(GridEX grid, UIComboBox comboBox)
        {
            comboBox.Items.Clear();

            if (grid.RowCount == 0) return;

            foreach (GridEXRow row in grid.GetDataRows())
            {
                var stepOrder = (decimal)row.Cells["Order"].Value;
                var stepDescription = row.Cells["Order"].Value.ToString() + " - " + row.Cells["Type"].Value.ToString() + " - " + row.Cells["Description"].Value.ToString();

                comboBox.Items.Add(stepDescription, stepOrder);
            }
        }

        public static void LoadComboStepsGrid(GridEX grid, UIComboBox comboBox, decimal order)
        {
            comboBox.Items.Clear();

            if (grid.RowCount <= 1) return;

            foreach (GridEXRow row in grid.GetDataRows())
            {
                var stepOrder = Convert.ToInt32(row.Cells["Order"].Value);
                if (stepOrder == order) continue;
                if (row.Cells["Type"].Value.ToString() == "IF" ||
                    row.Cells["Type"].Value.ToString() == "Delay")
                    continue;

                var stepDescription = row.Cells["Order"].Value.ToString() + " - " + row.Cells["Type"].Value.ToString() + " - " + row.Cells["Description"].Value.ToString();

                comboBox.Items.Add(stepDescription, stepOrder);
            }
        }

        public static void LoadComboStepsParentGrid(GridEX grid, UIComboBox comboBox, decimal order)
        {
            comboBox.Items.Clear();

            if (grid.RowCount == 0) return;

            foreach (GridEXRow row in grid.GetDataRows())
            {
                var stepOrder = (decimal)row.Cells["Order"].Value;
                if (stepOrder == order) continue;
                if (row.Cells["Type"].Value.ToString() == "Delay" || row.Cells["Type"].Value.ToString() == "IF") continue;
                //var stepDescription = row.Cells["Order"].Value.ToString() + " - " + row.Cells["Type"].Value.ToString() + " - " + row.Cells["StepName"].Value.ToString();
                var stepDescription = row.Cells["Order"].Value.ToString() + " - " + row.Cells["StepName"].Value.ToString();

                comboBox.Items.Add(stepDescription, stepOrder);

                foreach (GridEXRow rowFilha in row.GetChildRows())
                {
                    if(rowFilha.Cells["Order"].Value == null)
                        continue;

                    var stepOrderChild = (decimal)rowFilha.Cells["Order"].Value;
                    if (stepOrderChild == order) continue;
                    if (rowFilha.Cells["Type"].Value.ToString() == "Delay" || rowFilha.Cells["Type"].Value.ToString() == "IF") continue;
                    var stepDescriptionChild = rowFilha.Cells["Order"].Value.ToString() + " - " + rowFilha.Cells["StepName"].Value.ToString();

                    comboBox.Items.Add(stepDescriptionChild, stepOrderChild);
                }
            }
        }

        public static void LoadComboStepConditionals(GridEX grid, UIComboBox comboBox)
        {
            comboBox.Items.Clear();

            if (grid.RowCount == 0) return;

            foreach (GridEXRow row in grid.GetDataRows())
            {
                if (row.Cells["Type"].Value.ToString() == "IF") continue;
                var stepOrder = (decimal)row.Cells["Order"].Value;
                var stepDescription = row.Cells["Order"].Value.ToString() + " - " + row.Cells["Type"].Value.ToString() + " - " + row.Cells["Description"].Value.ToString();

                comboBox.Items.Add(stepDescription, stepOrder);
            }
        }

        public static void LoadComboComunicationInterface(UIComboBox comboBox)
        {
            MongoDbContext mongoDbContext = new MongoDbContext();
            InterfaceRepository interfaceRepository = new InterfaceRepository(mongoDbContext);
            InterfaceService interfaceService = new InterfaceService(interfaceRepository);

            var interfaces = interfaceService.GetAll();

            if (interfaces.Any())
            {
                comboBox.Items.Clear();

                foreach (var item in interfaces)
                {
                    comboBox.Items.Add($"{item.Identifier} {item.Code}", item.Id);
                }
            }
        }

        public static void LoadComboList<T>(UIComboBox comboBox, List<T> list) where T : IGenericComboBox
        {
            comboBox.Items.Clear();

            if (!list.Any()) return;
            foreach (T item in list)
            {
                comboBox.Items.Add(item.Name, item.Id);
            }

        }

        public static void LoadComboDevicesConnectedVisa(UIComboBox comboBox, IEnumerable<string> list)
        {
            comboBox.Items.Clear();

            if (!list.Any()) return;
            foreach (var item in list)
            {
                comboBox.Items.Add(item, item);
            }

        }

        public static Task Delay(decimal seconds)
        {
            var tcs = new TaskCompletionSource<bool>();
            if (seconds == 0) seconds = 1;
            System.Timers.Timer timer = new System.Timers.Timer();
            timer.Elapsed += (obj, args) =>
            {
                tcs.TrySetResult(true);
            };
            timer.Interval = (double)(seconds*1000);
            timer.AutoReset = false;
            timer.Start();
            return tcs.Task;
        }

        public static TreeNode GetNode(string name, TreeNode rootNode)
        {
            foreach (TreeNode node in rootNode.Nodes)
            {
                if (node.Name.Equals(name)) return node;
                TreeNode next = GetNode(name, node);
                if (next != null) return next;
            }
            return null;
        }


        public static TreeNode GetNodeByName(TreeNodeCollection nodes, string searchtext)
        {
            TreeNode n_found_node = null;
            bool b_node_found = false;

            foreach (TreeNode node in nodes)
            {

                if (node.Name.TrimEnd() == searchtext)
                {
                    b_node_found = true;
                    n_found_node = node;

                    return n_found_node;
                }

                if (!b_node_found)
                {
                    n_found_node = GetNodeByName(node.Nodes, searchtext);

                    if (n_found_node != null)
                    {
                        return n_found_node;
                    }
                }
            }
            return null;
        }

        public static TreeNode GetNodeByText(TreeNodeCollection nodes, string searchtext)
        {
            TreeNode n_found_node = null;
            bool b_node_found = false;

            foreach (TreeNode node in nodes)
            {

                if (node.Text.TrimEnd() == searchtext)
                {
                    b_node_found = true;
                    n_found_node = node;

                    return n_found_node;
                }

                if (!b_node_found)
                {
                    n_found_node = GetNodeByText(node.Nodes, searchtext);

                    if (n_found_node != null)
                    {
                        return n_found_node;
                    }
                }
            }
            return null;
        }

        public static void RemoveCheckedNodes(TreeNodeCollection nodes)
        {
            List<TreeNode> checkedNodes = new List<TreeNode>();

            foreach (TreeNode node in nodes)
            {
                if (node.Checked)
                    checkedNodes.Add(node);
            }

            foreach (TreeNode checkedNode in checkedNodes)
            {
                nodes.Remove(checkedNode);
            }
        }

        public static void RemoveCheckedNodes<T>(TreeNodeCollection nodes, List<T> list) where T : IGenericNodeList
        {
            List<TreeNode> checkedNodes = new List<TreeNode>();

            foreach (TreeNode node in nodes)
            {
                if (!node.Checked) continue;

                checkedNodes.Add(node);
                var itemList = list.Where(x => $"{x.Identifier} - {x.Name}" == node.Text).FirstOrDefault();

                var contain = list.Contains(itemList);
                var result = list.Remove(itemList);
                Console.WriteLine(result);
            }

            foreach (TreeNode checkedNode in checkedNodes)
            {
                nodes.Remove(checkedNode);
            }
        }

        public static bool RemoveNode<T>(TreeNodeCollection nodes, TreeNode node, List<T> list) where T : IGenericNodeList
        {
                if (node == null) return false;
                
                var itemList = list.Where(x => $"{x.Name}" == node.Text).FirstOrDefault();

                if (list.Contains(itemList))
                {
                    list.Remove(itemList);
                    nodes.Remove(node);
                    return true;
                }

            return false;
        }

        public static bool RemoveNodeComando<T>(TreeNodeCollection nodes, TreeNode node, T list) where T : Dictionary<string, string>
        {
            if (node == null) return false;

            var itemList = list.Where(x => $"{x.Key} - {x.Value}" == node.Text).FirstOrDefault();

            if (itemList.Key is null)
                return false;

            if (list.Contains(itemList))
            {
                list.Remove(itemList.Key);
                nodes.Remove(node);
                return true;
            }

            return false;
        }

        public static bool RemoveNodeDynamicComando<T>(TreeNodeCollection nodes, TreeNode node, T list, int protocol) where T : List<DynamicCommand>
        {
            if (node == null) return false;

            var itemList = new DynamicCommand();

            if (protocol == Convert.ToInt32(ProtocolEnum.SCPI))
            {
                itemList = list.Where(x => $"{x.Name.ToLower()} - {x.Command.ToLower()}" == node.Text.ToLower()).FirstOrDefault();
            }
            else
            {
                itemList = list.Where(x => $"{x.Name.ToLower()} - {x.Command.ToLower()} ({(x.TipoComandoCAN == 0 ? "escrita" : "leitura")})" == node.Text.ToLower()).FirstOrDefault();
            }

            //var itemList = list.Where(x => $"{x.Name.ToLower()} - {x.Command.ToLower()} ({(x.TipoComandoCAN == 0 ? "escrita" : "leitura")})" == node.Text.ToLower()).FirstOrDefault();

            if (itemList == null || itemList.Name == null)
                return false;

            if (list.Contains(itemList))
            {
                list.Remove(itemList);
                nodes.Remove(node);
                return true;
            }

            return false;
        }

        public static void RemoveNodeInstrument<T>(TreeNodeCollection nodes, TreeNode node, List<T> list) where T : IGenericInstrumentModelNodeList
        {
            if (node == null) return;

            var itemList = list.Where(x => $"{x.Instrument.Identifier} - {x.Instrument.Name}" == node.Text).FirstOrDefault();

            if (list.Contains(itemList))
            {
                list.Remove(itemList);
                nodes.Remove(node);
            }
        }

        public static int GetRowIndexByOrdem(GridEX grid, decimal ordem, string status, string resultado, string duracao, Color color)
        {
            var rows = grid.GetRows().Cast<GridEXRow>()
                           .Select((row, index) => new { row, index })
                           .Where(x => x.row.RowType == RowType.Record &&
                                       x.row.Cells["Order"].Value != null &&
                                       Convert.ToDecimal(x.row.Cells["Order"].Value) == ordem)
                           .FirstOrDefault();

            if (rows != null)
            {
                // Torna a linha atual
                grid.MoveTo(rows.row.Position);

                // Inicia edição
                rows.row.BeginEdit();

                // Atualiza valor da célula
                rows.row.Cells["Status"].Value = status;
                //rows.row.Cells["Status"].FormatStyle.ForeColor = Color.Green;

                rows.row.Cells["Result"].Value = resultado;
                rows.row.Cells["Result"].FormatStyle.ForeColor = Color.Green;

                if (duracao != "")
                    rows.row.Cells["Duration"].Value = duracao;

                // Finaliza edição
                rows.row.EndEdit();
            }
            else
            {
                foreach (GridEXRow rowPai in grid.GetRows())
                {
                    if (rowPai.RowType != RowType.Record)
                        continue;

                    // Percorre todas as linhas filhas (ChildTables) da linha pai
                    foreach (GridEXRow rowFilha in rowPai.GetChildRows())
                    {
                        if (rowFilha.RowType != RowType.Record)
                            continue;

                        if (rowFilha.Cells["OrderParent"].Value != null &&
                          (decimal)rowFilha.Cells["OrderParent"].Value > 0 &&
                          (decimal)rowPai.Cells["Order"].Value == (decimal)rowFilha.Cells["OrderParent"].Value)
                        {

                            if((decimal)rowFilha.Cells["Order"].Value == ordem)
                            {
                                rowFilha.BeginEdit();
                                // Atualiza valor da célula
                                rowFilha.Cells["Status"].Value = status;
                                rowFilha.Cells["Result"].Value = resultado;
                                rowFilha.Cells["Result"].FormatStyle.ForeColor = Color.Green;

                                if (duracao != "")
                                    rowFilha.Cells["Duration"].Value = duracao;

                                rowFilha.EndEdit();
                            }
                        }

                        // Se houver mais níveis de hierarquia, pode repetir o processo:
                        foreach (GridEXRow rowNeta in rowFilha.GetChildRows())
                        {
                            if (rowNeta.RowType != RowType.Record)
                                continue;

                            if (rowNeta.Cells["OrderParent"].Value != null &&
                                    (decimal)rowNeta.Cells["OrderParent"].Value > 0 &&
                                    (decimal)rowFilha.Cells["Order"].Value == (decimal)rowNeta.Cells["OrderParent"].Value)
                            {
                                if ((decimal)rowNeta.Cells["Order"].Value != ordem)
                                    continue;

                                rowNeta.BeginEdit();
                                // Atualiza valor da célula
                                rowNeta.Cells["Status"].Value = status;
                                rowNeta.Cells["Result"].Value = resultado;
                                rowNeta.Cells["Result"].FormatStyle.ForeColor = Color.Green;

                                if (duracao != "")
                                    rowNeta.Cells["Duration"].Value = duracao;
                                rowNeta.EndEdit();
                            }
                        }
                    }
                }
            }

            grid.Update();
            grid.Refresh();

            return rows?.index ?? -1;
        }

        public static List<TestPlanAddStepGridModel> ReordenarLinha(List<TestPlanAddStepGridModel> dados, int idRegistro, int novaPosicao)
        {
            // Garantir que nova posição seja válida
            if (novaPosicao < 1 || novaPosicao > dados.Count)
                return dados;

            // Localiza a linha que vai ser movida
            TestPlanAddStepGridModel linhaMovida = dados.AsEnumerable().FirstOrDefault(r => (int)r.Order == idRegistro);

            if (linhaMovida == null)
                return dados;

            // Pega a posição atual
            int posicaoAtual = (int)linhaMovida.Order;

            if (posicaoAtual == novaPosicao)
                return dados; // nada muda

            // Move para cima
            if (novaPosicao < posicaoAtual)
            {
                foreach (TestPlanAddStepGridModel row in dados)
                {
                    int ordem = (int)row.Order;
                    if (ordem >= novaPosicao && ordem < posicaoAtual)
                    {
                        row.Order = ordem + 1;
                    }
                }
            }
            // Move para baixo
            else
            {
                foreach (TestPlanAddStepGridModel row in dados)
                {
                    int ordem = (int)row.Order;
                    if (ordem <= novaPosicao && ordem > posicaoAtual)
                    {
                        row.Order = ordem - 1;
                    }
                }
            }

            // Atualiza a linha movida
            linhaMovida.Order = novaPosicao;

            return dados;
        }

        public static DataSet CriarDataSetHierarquicoDinamicoOld(List<TestPlanAddStepGridModel> etapas)
        {
            Type tipo = typeof(TestPlanAddStepGridModel);

            DataTable dtPai = new DataTable("TableMain");
            DataTable dtFilho = new DataTable("TableChild");

            // Adiciona colunas dinamicamente
            foreach (var prop in tipo.GetProperties())
            {
                // Se quiser ignorar propriedades complexas, pode filtrar aqui
                dtPai.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                dtFilho.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            var etapasFilhas = etapas.Where(x => x.OrderParent > 0);

            var etapasPai = etapas.Where(x => etapasFilhas.Select(y => y.OrderParent).Contains(x.Order) || x.OrderParent == null || x.OrderParent <= 0);

            // Preenche etapas pai
            foreach (var etapa in etapasPai)
            {
                var row = dtPai.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtPai.Rows.Add(row);
            }

            // Preenche etapas filhas
            foreach (var etapa in etapasFilhas)
            {
                var row = dtFilho.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtFilho.Rows.Add(row);
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dtPai);
            ds.Tables.Add(dtFilho);

            // Cria relação pai-filho
            ds.Relations.Add("MainToChild", dtPai.Columns["Order"], dtFilho.Columns["OrderParent"]);

            return ds;
        }

        public static DataSet CriarDataSetHierarquicoDinamicoCorreto(List<TestPlanAddStepGridModel> etapas)
        {
            Type tipo = typeof(TestPlanAddStepGridModel);

            DataTable dtPai = new DataTable("TableMain");
            DataTable dtFilho = new DataTable("TableChild");

            // Adiciona colunas dinamicamente
            foreach (var prop in tipo.GetProperties())
            {
                dtPai.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                dtFilho.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            var etapasFilhas = etapas.Where(x => x.OrderParent > 0);
            var etapasPai = etapas.Where(x => etapasFilhas.Select(y => y.OrderParent).Contains(x.Order) || x.OrderParent == null || x.OrderParent <= 0);

            // Preenche etapas pai
            foreach (var etapa in etapasPai)
            {
                var row = dtPai.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtPai.Rows.Add(row);
            }

            // Remove o último dado duplicado da coluna 'Order'
            var orderGroups = dtPai.AsEnumerable()
                .Select((row, idx) => new { Row = row, Index = idx, Order = row.Field<decimal>("Order") })
                .GroupBy(x => x.Order)
                .Where(g => g.Count() > 1);

            foreach (var group in orderGroups)
            {
                var last = group.Last();
                dtPai.Rows.RemoveAt(last.Index);
            }

            // Preenche etapas filhas
            foreach (var etapa in etapasFilhas)
            {
                var row = dtFilho.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtFilho.Rows.Add(row);
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dtPai);
            ds.Tables.Add(dtFilho);

            // Cria relação pai-filho
            ds.Relations.Add("MainToChild", dtPai.Columns["Order"], dtFilho.Columns["OrderParent"]);

            return ds;
        }

        public static DataSet CriarDataSetHierarquicoDinamico(List<TestPlanAddStepGridModel> etapas)
        {
            Type tipo = typeof(TestPlanAddStepGridModel);

            DataTable dtPai = new DataTable("TableMain");
            DataTable dtFilho = new DataTable("TableChild");
            DataTable dtNeto = new DataTable("TableGrandChild");

            // Adiciona colunas dinamicamente
            foreach (var prop in tipo.GetProperties())
            {
                dtPai.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                dtFilho.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                dtNeto.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            // Identifica filhos e netos
            var etapasFilhas = etapas.Where(x => x.OrderParent > 0).ToList();
            var etapasNetas = etapasFilhas.Where(x => etapasFilhas.Any(f => f.Order == x.OrderParent)).ToList();
            var etapasFilhasSemNetos = etapasFilhas.Except(etapasNetas).ToList();
            var etapasPai = etapas.Where(x => x.OrderParent == null || x.OrderParent <= 0).ToList();

            // Preenche etapas pai
            foreach (var etapa in etapasPai)
            {
                var row = dtPai.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtPai.Rows.Add(row);
            }

            // Remove o último dado duplicado da coluna 'Order'
            var orderGroups = dtPai.AsEnumerable()
                .Select((row, idx) => new { Row = row, Index = idx, Order = row.Field<decimal>("Order") })
                .GroupBy(x => x.Order)
                .Where(g => g.Count() > 1);

            foreach (var group in orderGroups)
            {
                var last = group.Last();
                dtPai.Rows.RemoveAt(last.Index);
            }

            // Preenche etapas filhas (apenas filhos diretos do pai)
            foreach (var etapa in etapasFilhasSemNetos)
            {
                var row = dtFilho.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtFilho.Rows.Add(row);
            }

            // Preenche etapas netas (filhos de filhos)
            foreach (var etapa in etapasNetas)
            {
                var row = dtNeto.NewRow();
                foreach (var prop in tipo.GetProperties())
                    row[prop.Name] = prop.GetValue(etapa, null) ?? DBNull.Value;
                dtNeto.Rows.Add(row);
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dtPai);
            ds.Tables.Add(dtFilho);
            ds.Tables.Add(dtNeto);

            // Cria relação pai-filho
            ds.Relations.Add("MainToChild", dtPai.Columns["Order"], dtFilho.Columns["OrderParent"]);
            // Cria relação filho-neto
            ds.Relations.Add("ChildToGrandChild", dtFilho.Columns["Order"], dtNeto.Columns["OrderParent"]);

            return ds;
        }


    }
}
