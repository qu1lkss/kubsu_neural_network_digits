using System.Threading.Tasks;

namespace MO31_Leonov_Digits.NeuroNet;

class OutputLayer : Layer
{
    public OutputLayer(int non, int nopn, NeuronType nt, string type) :
        base(non, nopn, nt, type)
    {
    }

    // прямой проход
    public override void Recognize(Network net, Layer nextLayer)
    {
        double e_sum = 0;
        for (int i = 0; i < neurons.Length; i++)
            e_sum += neurons[i].Output;

        for (int i = 0; i < neurons.Length; i++)
            net.Fact[i] = neurons[i].Output / e_sum;
    }

    // Обратный проход
    public override double[] BackwardPass(double[] errors)
    {
        double[] gr_sum = new double[numofprevneurons];

        //вычисление градиентных сумм выходного слоя
        for (int j = 0; j < numofprevneurons; j++)
        {
            double sum = 0;
            for (int k = 0; k < numofneurons; k++)
                sum += neurons[k].Weights[j + 1] * errors[k];

            gr_sum[j] = sum;
        }

        for (int i = 0; i < numofneurons; i++) // цикл коррекции синаптических весов
            UpdateNeuronWeights(i, errors[i]);

        return gr_sum;
    }
}
