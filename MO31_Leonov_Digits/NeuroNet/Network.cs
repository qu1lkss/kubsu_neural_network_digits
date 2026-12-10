using System.Threading.Tasks;

namespace MO31_Leonov_Digits.NeuroNet;

class Network
{
    internal const int TrainingEpochs = 5;

    //все слои сети
    private InputLayer input_layer = null;
    private HiddenLayer hidden_layer1 = new HiddenLayer(70, 15, NeuronType.Hidden, "HiddenLayer1") { LearningRate = 0.0015857d };
    private HiddenLayer hidden_layer2 = new HiddenLayer(36, 70, NeuronType.Hidden, "HiddenLayer2") { LearningRate = 1.1432d };
    private OutputLayer output_layer = new OutputLayer(10, 36, NeuronType.Output, "OutputLayer") { LearningRate = 0.0015519d };

    private double[] fact = new double[10];//массив фактического выхода сети
    private double[] e_error_avr;// среднее значение энергии ошибки эпохи обучения

    // свойства
    public double HiddenLayer1LearningRate
    {
        get => hidden_layer1.LearningRate;
        set => hidden_layer1.LearningRate = value;
    }

    public double HiddenLayer2LearningRate
    {
        get => hidden_layer2.LearningRate;
        set => hidden_layer2.LearningRate = value;
    }

    public double OutputLayerLearningRate
    {
        get => output_layer.LearningRate;
        set => output_layer.LearningRate = value;
    }

    public double[] Fact { get => fact; } //массив фактического выхода сети

    // среднее значение энергии ошибки эпохи обучения
    public double[] E_error_avr { get => e_error_avr; set => e_error_avr = value; }

    //конструктор
    public Network() { }

    // Загрузка или создание весов всех слоёв перед первым распознаванием.
    public async Task InitializeAsync()
    {
        await hidden_layer1.InitializeAsync();
        await hidden_layer2.InitializeAsync();
        await output_layer.InitializeAsync();
    }

    //прямой проход сети
    public void ForwardPass(double[] netInput)
    {
        hidden_layer1.Data = netInput;
        hidden_layer1.Recognize(null, hidden_layer2);
        hidden_layer2.Recognize(null, output_layer);
        output_layer.Recognize(this, null);
    }

    //непосредственно обучение
    public async Task Train(Network net) //backpropagation method
    {
        input_layer = new InputLayer(NetworkMode.Train); // инициализация входного слоя для
                                                         // формирования множества обучающих образцов

        double tmpSumError; // временная переменная суммы ошибок
        double[] errors; // вектор (массив) сигнала ошибки выходного слоя
        double[] temp_gsums1; // вектор градиента 1-го скрытого слоя
        double[] temp_gsums2; // вектор градиента 2-го скрытого слоя

        e_error_avr = new double[TrainingEpochs];
        for (int k = 0; k < TrainingEpochs; k++) // перебор эпох обучения
        {
            e_error_avr[k] = 0; // в начале каждой эпохи обучения значение средней энергии ошибки обнуляется
            input_layer.Shuffling_Array_Rows(input_layer.Trainset); // перетасовка обучающей выборки
            for (int i = 0; i < input_layer.Trainset.GetLength(0); i++) // цикл перебора обучающих образов
            {
                double[] tmpTrain = new double[15]; // обучающий образ
                for (int j = 0; j < tmpTrain.Length; j++)
                    tmpTrain[j] = input_layer.Trainset[i, j + 1];

                //прямой проход
                ForwardPass(tmpTrain);// прямой проход обучающего образа

                //вычисление ошибки по итерации
                tmpSumError = 0; // для каждого обучающего образа сумма ошибок обнуляется
                errors = new double[fact.Length]; // переопределение массива сигнала ошибки выходного слоя
                for (int x = 0; x < errors.Length; x++)
                {
                    if (x == input_layer.Trainset[i, 0]) // если номер выходного нейрона совпадает с правильной цифрой
                        errors[x] = 1.0 - fact[x];
                    else
                        errors[x] = -fact[x]; // errors[x] = 0.0 - net.fact[x];

                    tmpSumError += errors[x] * errors[x] / 2;
                }
                e_error_avr[k] += tmpSumError / errors.Length; // суммарное значение энергии ошибки за эпоху

                //обратный проход и коррекция весов !!!!!!!
                temp_gsums2 = output_layer.BackwardPass(errors);
                temp_gsums1 = hidden_layer2.BackwardPass(temp_gsums2);
                hidden_layer1.BackwardPass(temp_gsums1);
            }
            e_error_avr[k] /= input_layer.Trainset.GetLength(0); // среднее значение энергии ошибки за эпоху
        }

        input_layer = null; // обнуление (уборка) входного слоя

        //запись скорректированных весов в "память"
        await hidden_layer1.SaveWeightsAsync();
        await hidden_layer2.SaveWeightsAsync();
        await output_layer.SaveWeightsAsync();
    }

    //тестирование сети
    public void Test()
    {
        input_layer = new InputLayer(NetworkMode.Test); // инициализация входного слоя для формирования множества тестовых образов
        int epoches = 2; // количество эпох тестирования
        double tmpSumError; // временная переменная суммы ошибок
        double[] errors; // вектор (массив) сигнала ошибки выходного слоя

        e_error_avr = new double[epoches];
        for (int k = 0; k < epoches; k++) // перебор эпох тестирования
        {
            e_error_avr[k] = 0; // вначале каждой эпохи обучения значение средней энергии ошибки эпохи обнуляется
            //input_layer.Shuffling_Array_Rows(input_layer.Testset); //перетасовка тестовой выборки методом Фишера-Йетса
            for (int i = 0; i < input_layer.Testset.GetLength(0); i++)
            {
                double[] tmpTest = new double[15];
                for (int j = 0; j < tmpTest.Length; j++)
                    tmpTest[j] = input_layer.Testset[i, j + 1];

                //прямой проход
                ForwardPass(tmpTest);// прямой проход тестового образа

                //вычисление ошибки по итерации
                tmpSumError = 0; // для каждого обучающего образа среднее значение ошибки этого образа обнуляется
                errors = new double[fact.Length]; // переопределение массива сигнала ошибки выходного слоя
                for (int x = 0; x < errors.Length; x++)
                {
                    if (x == input_layer.Testset[i, 0]) // если номер выходного нейрона совпадает с заданным откликом
                        errors[x] = 1.0 - fact[x];
                    else
                        errors[x] = -fact[x]; // errors[x] = 0.0 - net.fact[x];

                    tmpSumError += errors[x] * errors[x] / 2; // энергия ошибки 0.5*err^2
                }
                e_error_avr[k] += tmpSumError / errors.Length; // суммарное значение энергии ошибки
            }
            e_error_avr[k] /= input_layer.Testset.GetLength(0); // среднее значение энергии ошибки k-ой эпохи
        }
        input_layer = null; // обнуление (уборка) входного слоя
    }
}
