using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Construction
{
    public class Builder
    {

        /// Должен рассчитывать количество рулонов обоев, которое подходит для оклейки комнаты с определенными характеристиками.

        public int PasteWallpaper(double roomWidth, double roomLength, double roomHeight,
                               double windowHeight, double windowWidth,
                               double doorHeight, double doorWidth,
                               double rollWidth)
        {
            if (roomWidth <= 0 || roomLength <= 0 || roomHeight <= 0)
                throw new ArgumentException("Размеры комнаты должны быть положительными");

            if (rollWidth != 0.5 && rollWidth != 1.0)
                throw new ArgumentException("Ширина рулона должна быть 0.5 или 1 м");

            // Площадь всех стен
            double totalWallsArea = 2 * (roomWidth + roomLength) * roomHeight;

            // Площадь окон и дверей
            double windowArea = windowHeight * windowWidth;
            double doorArea = doorHeight * doorWidth;

            // Полезная площадь для оклейки
            double usefulArea = totalWallsArea - windowArea - doorArea;

            // Площадь одного рулона
            double rollArea = rollWidth * 10.5;

            // Количество рулонов с запасом 10%
            double rollsNeeded = usefulArea / rollArea * 1.1;

            return (int)Math.Ceiling(rollsNeeded);
        
        }


        /// Должен рассчитать какое количество метров линолеума нужно закупить для покрытия пола в комнате определенной характеристики.

        public double LayLinoleum(double roomWidth, double roomLength, double linoleumWidth)
        {
            if (roomWidth <= 0 || roomLength <= 0)
                throw new ArgumentException("Размеры комнаты должны быть положительными");

            double[] allowedWidths = { 2.0, 2.5, 3.0, 3.5 };
            if (Array.IndexOf(allowedWidths, linoleumWidth) == -1)
                throw new ArgumentException("Ширина линолеума должна быть 2, 2.5, 3 или 3.5 м");

            // Количество полос линолеума
            double stripsNeeded = Math.Ceiling(roomWidth / linoleumWidth);

            // Длина каждой полосы (длина комнаты + запас 5%)
            double stripLength = roomLength * 1.05;

            // Общее количество метров
            return stripsNeeded * stripLength;
        }


        /// Должен рассчитать какое количество банок водоэмульсионной краски необходимое для покраски потолка комнаты.

        public int CeilingPainting(double roomWidth, double roomLength,
                                 double paintConsumption, double canVolume)
        {
            if (roomWidth <= 0 || roomLength <= 0)
                throw new ArgumentException("Размеры комнаты должны быть положительными");

            if (paintConsumption <= 0 || canVolume <= 0)
                throw new ArgumentException("Расход краски и объем банки должны быть положительными");

            // Площадь потолка
            double ceilingArea = roomWidth * roomLength;

            // Общее количество краски с запасом 15%
            double totalPaint = ceilingArea * paintConsumption * 1.15;

            // Количество банок
            double cansNeeded = totalPaint / canVolume;

            return (int)Math.Ceiling(cansNeeded);
        }
    }
}
