using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace Byg_din_robot
{
    public class Robot
    {
        private Body _body;
        private Head _head;
        private Leg _leftLeg, _rightLeg;
        private Arm _leftArm, _rightArm;

        public Robot()
        {
            _body = new Body();
            _head = new Head();
            _leftArm = new Arm();
            _rightArm = new Arm();
            _leftLeg = new Leg();
            _rightLeg = new Leg();


        }

        public void Start()
        {
            _body.HearBeat();
            _head.TurnOn();
            _leftLeg.LeftWalk();
            _rightLeg.RightWalk();
            Console.ReadKey();



        }

    }




    public class Body
    {
        

        public Body()
        {


        }

        public void HearBeat()
        {
            Console.WriteLine("Robotten er startet , mit hjerte banker normalt.");

        }
    }


    public class Head
        {
        private Eye _leftEye;
        private Eye _rightEye;

            public Head()
            {
            _leftEye = new Eye();
            _rightEye = new Eye();
            _leftEye.Blink(1);

            }

            public void TurnOn()
            {
            _rightEye.Blink(2);
            Console.WriteLine("O_O");
            Thread.Sleep(2000);
            Console.WriteLine("O_-");
        }

        }


        public class Eye
        {
            public Eye()
            {



            }

            public void Blink (int durationSecounds)
            {



            }


        }



        public class Arm
        {
            public Arm()
            {


            }


        }

        public class Leg
        {


            public Leg()
            {



        }

        public void LeftWalk() 
        {
            Thread.Sleep(2000);
            Console.WriteLine("I'm Walking towards you , starting with my left leg . ");

        }

        public void RightWalk()
        {
            Thread.Sleep(2000);
            Console.WriteLine("Now im moving my Right leg towards you  ");

        }




    }

}
