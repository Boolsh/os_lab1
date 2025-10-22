using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//I.Реализовать задачу «Поставщик-потребитель». Поставщик генерирует
//данные и отправляет их в общий буфер. Размер буфера ограничен.
//Потребитель забирает данные из буфера. Поставщик не может
//положить данные, если в буфере нет свободных мест. Потребитель не
//может взять данные, если буфер пуст. Поставщик и потребитель не
//могут одновременно работать с буфером.
//Создать Windows-приложение. Каждый поставщик и каждый
//потребитель — поток. Буфер описан как собственный класс, который
//внутри может использовать соответствующий библиотечный
//контейнер. Средства синхронизации встроены в буфер в команды
//«положить» и «взять». На форме должны отображаться состояние
//буфера и состояние поставщика и потребителя, должна быть
//возможность приостановить и возобновить потоки.
//Варианты заданий по представлению буфера(a), по средствам
//синхронизации(b), по задаче(c). 
//a. Представление буфера
//1) Стек
//b. Средства синхронизации. 
//3) Монитор(Enter-Exit). 
//c. Задача
//5) Создать многопоточное приложение, в котором главный
//поток создает три потока: первый поток создает сообщение и
//помещает его в первый буфер, второй поток забирает сообщение из
//первого буфера, добавляет к сообщению свою информацию и
//передает сообщение во второй буфер, третий поток забирает
//сообщение из второго буфера и добавляет к нему свою информацию и
//сообщает об этом. 


namespace os_lab1
{
    public partial class Form1 : Form
    {
        private SynchronizedStack<string> buffer1;
        private SynchronizedStack<string> buffer2;
        private Producer producer;
        private Processor processor;
        private Consumer consumer;
        private System.Windows.Forms.Timer uiTimer;
        private bool isRunning = false;
        private bool isPaused = false;

        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
           
        }
        private void InitializeApplication()
        {
            buffer1 = new SynchronizedStack<string>(5);
            buffer2 = new SynchronizedStack<string>(5);

            producer = new Producer(buffer1);
            processor = new Processor(buffer1, buffer2);
            consumer = new Consumer(buffer2);

            producer.OnProduced += msg => AddLog($"Producer: {msg}");
            processor.OnProcessed += msg => AddLog($"Processor: {msg}");
            consumer.OnConsumed += msg => AddLog($"Consumer: {msg}");

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 100;
            uiTimer.Tick += (s, e) => UpdateUI();

            UpdateButtonsState();
        }
        private void UpdateButtonsState()
        {
            startButton.Enabled = !isRunning;
            stopButton.Enabled = isRunning;   
            pauseButton.Enabled = isRunning && !isPaused; 
            resumeButton.Enabled = isRunning && isPaused; 
        }

        private void AddLog(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddLog), text);
                return;
            }
            logListBox.Items.Insert(0, text);
        }

        private void UpdateUI()
        {
            buffer1ListBox.Items.Clear();
            buffer2ListBox.Items.Clear();

            foreach (var item in buffer1.GetSnapshot()) buffer1ListBox.Items.Add(item);
            foreach (var item in buffer2.GetSnapshot()) buffer2ListBox.Items.Add(item);

            buffer1Label.Text = $"Буфер 1: {buffer1.Count}/5";
            buffer2Label.Text = $"Буфер 2: {buffer2.Count}/5";
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            producer.Start();
            processor.Start();
            consumer.Start();
            uiTimer.Start();
            AddLog("Все потоки запущены");

            isRunning = true;
            isPaused = false;
            UpdateButtonsState();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            producer.Stop();
            processor.Stop();
            consumer.Stop();
            uiTimer.Stop();
            AddLog("Все потоки остановлены");

            isRunning = false;
            isPaused = false;
            UpdateButtonsState();
        }

        private void pauseButton_Click(object sender, EventArgs e)
        {
            producer.Pause();
            processor.Pause();
            consumer.Pause();
            AddLog("Все потоки приостановлены");

            isPaused = true;
            UpdateButtonsState();
        }

        private void resumeButton_Click(object sender, EventArgs e)
        {
            producer.Resume();
            processor.Resume();
            consumer.Resume();
            AddLog("Все потоки возобновлены");

            isPaused = false;
            UpdateButtonsState();
        }
    }
}

