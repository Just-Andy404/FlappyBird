using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Properties
{
    internal class Pipe
    {
        public float x;
        public float y;
        public int sizeX, sizeY;
        public Image imgPipe;

        public Pipe(float x, float y, bool isRotate = false)
        {
            this.x = x;
            this.y = y;

            sizeX = 80;
            sizeY = 250;

            imgPipe = Properties.Resources.pipe;
            if (isRotate)
            {
                imgPipe.RotateFlip(RotateFlipType.Rotate180FlipX);
            }
        }
    }
}
