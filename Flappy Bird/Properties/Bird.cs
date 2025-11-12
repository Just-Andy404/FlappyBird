using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Properties
{
    public class Bird
    {
        public float x, y;
        
        public int size;
        public Image imgBird;

        public float gravityValue;
        public bool isAlive;

        public Bird(float x, float y)
        {
            this.x = x;
            this.y = y;

            size = 60;
            gravityValue = 0.125f;
            isAlive = true;
         
            imgBird = Properties.Resources.bird;
        }
    }
}
