using OpenTap;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Shared
{
    [Display("File Result Listener", Group: "Loggers", Description: "Salva os logs e resultados das etapas em um arquivo .txt")]
    public class FileResultListener : ResultListener, IDisposable
    {
        private TextBox _textBox;
        private StreamWriter _writer;
        private string _filePath;
        private DateTime _startTime;
        private readonly SynchronizationContext _syncContext;
        // Keeps track of all the currently running test steps.
        readonly Dictionary<Guid, TestStepRun> activeTestStepRuns = new Dictionary<Guid, TestStepRun>();

        public FileResultListener(TextBox textBox, SynchronizationContext syncContext)
        {
            // Define o caminho padrão
            string folder = Path.Combine(Environment.CurrentDirectory, "TestLogs");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, $"TestLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            _textBox = textBox;
            
            _writer = new StreamWriter(_filePath, append: false, Encoding.UTF8);
            _syncContext = syncContext;
        }

        private void Log(string message)
        {
            var fullMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";

            _writer.WriteLine(fullMessage);
            _writer.Flush();

            if (_textBox != null && !_textBox.IsDisposed)
            {
                _syncContext.Post(_ => _textBox.AppendText(fullMessage + Environment.NewLine), null);
            }
        }

        public override void OnTestPlanRunStart(TestPlanRun planRun)
        {
            _startTime = DateTime.Now;
            _writer.WriteLine($"Plano: {planRun.TestPlanName}");
            _writer.WriteLine($"Início: {_startTime:yyyy-MM-dd HH:mm:ss}");
            _writer.WriteLine();
            _writer.Flush();

            Log("▶ Plano de teste iniciado.");
        }

        public override void OnTestStepRunStart(TestStepRun stepRun)
        {
            // Add the run to the lookup table.
            activeTestStepRuns[stepRun.TestStepId] = stepRun;
            Log($"➡ Etapa iniciada: {stepRun.TestStepName}");
        }

        public override void OnTestStepRunCompleted(TestStepRun stepRun)
        {
            activeTestStepRuns.Remove(stepRun.TestStepId);
            Log($"⬅ Etapa finalizada: {stepRun.TestStepName} | Duração: {stepRun.Duration.TotalSeconds:F2}");
        }

        public override void OnTestPlanRunCompleted(TestPlanRun planRun, Stream logStream)
        {
            Log($"🏁 Plano de teste finalizado.");

            var endTime = DateTime.Now;
            _writer.WriteLine($"Término: {endTime:yyyy-MM-dd HH:mm:ss}");
            _writer.WriteLine($"Duração total: {(endTime - _startTime).TotalSeconds:F2} segundos");
            _writer.Flush();

        }

        public override void OnResultPublished(Guid stepRunId, ResultTable resultTable)
        {
            // This is where results are processed. This call was initiated by a call to Results.Publish.
            // all calls to this are guaranteed to happen between OnTestStepRunStart and OnTestStepRunCompleted for a given test step run.
            // all calls to the methods in a result listener are also guaranteed to be called sequentially (not in parallel). 

            base.OnResultPublished(stepRunId, resultTable);

            // get the run information corresponding to the run ID.
            TestStepRun stepRun = activeTestStepRuns[stepRunId];

            // Write some data from the result table.
            Log($"📊 ResultTableName={resultTable.Name} (TestStep={stepRun.TestStepName}).");

            // Write out the result table column names.
            StringBuilder sb = new StringBuilder();
            foreach (ResultColumn rc in resultTable.Columns)
            {
                sb.AppendFormat("\t{0}", rc.Name);
            }
            Log($"📊 {sb.ToString()}.");

            // Write out the rows for each column.  
            for (int rowIndex = 0; rowIndex < resultTable.Rows; rowIndex++)
            {
                sb.Clear();
                sb.AppendFormat("Row={0}\t", rowIndex);
                foreach (ResultColumn rc in resultTable.Columns)
                {
                    // Make sure to check to make sure each column has enough rows.
                    if (rowIndex < rc.Data.Length)
                    {
                        sb.AppendFormat("{0}\t", rc.Data.GetValue(rowIndex));
                    }
                    else
                    {
                        sb.AppendFormat("\t");
                    }
                }
                sb.Append(Environment.NewLine);
                Log($"📊 {sb.ToString()}.");
            }
        }

        public void Dispose()
        {
            _writer.Flush();
            _writer.Close();
        }
    }
}
