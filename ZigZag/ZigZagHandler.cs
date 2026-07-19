using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSLab.Script;
using TSLab.Script.Handlers;

namespace ZigZag
{
    [HandlerCategory("MyIndicators")]
    [HandlerName("ZigZag")]
    [Description("ЗигЗаг")]
    [InputsCount(1)]
    [Input(0, TemplateTypes.SECURITY, Name = "SECURITYSource")]
    [OutputsCount(1)]
    [OutputType(TemplateTypes.DOUBLE)]

    public class ZigZagHandler : IBar2DoubleHandler, IContextUses
    {
        public IContext Context { get; set; }

        [HandlerParameter(true, "1", Min = "0.1", Max = "10", Step = "0.1")]
        public double DeviationPct { get; set; }

        public IList<double> Execute(ISecurity sec)
        {
            int barsCount = sec.Bars.Count;
            if (!Context.IsLastBarUsed)
                barsCount--;

            double[] zzList = new double[barsCount];

            short dir = 0;
            double lastExt = 0;
            int revBarNum = 0;

            IList<double> highList = sec.GetHighPrices(Context);
            IList<double> lowList = sec.GetLowPrices(Context);

            for (int i = 1; i < barsCount; i++)
            {
                //Установка начального значения для ZZ
                if (dir == 0)
                {
                    if (highList[i] > highList[i - 1])
                        dir = 1;
                    if (lowList[i] < lowList[i - 1])
                        dir = -1;
                }

                //Установка нового максимума
                if (dir == 1)
                {
                    zzList[i] = 0;

                    if (lastExt < highList[i])
                    {
                        lastExt = highList[i];
                        revBarNum = i;
                    }
                    if ((lastExt - lowList[i]) / lastExt > DeviationPct / 100.0 && revBarNum != i)
                    {
                        dir = -1;
                        zzList[revBarNum] = lastExt;
                    }
                }

                //Установка нового минимума
                if (dir == -1)
                {
                    zzList[i] = 0;

                    if (lastExt > lowList[i])
                    {
                        lastExt = lowList[i];
                        revBarNum = i;
                    }
                    if ((highList[i] - lastExt) / lastExt > DeviationPct / 100.0 && revBarNum != i)
                    {
                        dir = 1;
                        zzList[revBarNum] = lastExt;

                        lastExt = highList[i];
                        revBarNum = i;
                    }
                }
            }

            return zzList;
        }
    }
}
