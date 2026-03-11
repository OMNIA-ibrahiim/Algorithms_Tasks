using Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Problem
{

    public class Problem : ProblemBase, IProblem
    {
        #region ProblemBase Methods
        public override string ProblemName { get { return "TaskSchedulingIII"; } }

        public override void TryMyCode()
        {

            /* WRITE 4~6 DIFFERENT CASES FOR TRACE, EACH WITH
             * 1) SMALL INPUT SIZE
             * 2) EXPECTED OUTPUT
             * 3) RETURNED OUTPUT FROM THE FUNCTION
             * 4) PRINT THE CASE 
             */

            double output, expected;

            int[] D1 = {4, 1, 2, 2};
            int[] P1 = {100, 20, 50, 50};
            expected = 200;
            
            output = PROBLEM_CLASS.RequiredFunction(D1, P1);
            PrintCase(D1, P1, output, expected);

            int[] D2 = { 2, 2, 1, 1, 8, 3 };
            int[] P2 = { 80, 60, 30, 70, 190, 20 };
            expected = 360;

            output = PROBLEM_CLASS.RequiredFunction(D2, P2);
            PrintCase(D2, P2, output, expected);

            int[] D3 = { 1, 1, 2, 3, 3, 3, 1 };
            int[] P3 = { 20, 30, 40, 50, 120, 190, 90 };
            expected = 400;

            output = PROBLEM_CLASS.RequiredFunction(D3, P3);
            PrintCase(D3, P3, output, expected);

            int[] D4 = { 3, 2, 3, 2, 4, 5, 9, 10, 19, 5 };
            int[] P4 = { 80, 50, 90, 100, 90, 140, 20, 20, 15, 90 };
            expected = 565;

            output = PROBLEM_CLASS.RequiredFunction(D4, P4);
            PrintCase(D4, P4, output, expected);


            int[] D5 = { 1, 1, 2, 3, 3, 5, 4, 4, 5 };
            int[] P5 = { 80, 10, 80, 60, 90, 95, 90, 100, 95};
            expected = 470;

            output = PROBLEM_CLASS.RequiredFunction(D5, P5);
            PrintCase(D5, P5, output, expected);


            int[] D6 = { 1, 1, 1, 6, 7, 5, 2, 2, 6, 6 };
            int[] P6 = { 100, 180, 200, 90, 80, 80, 60, 95, 90, 100 };
            expected = 735;

            output = PROBLEM_CLASS.RequiredFunction(D6, P6);
            PrintCase(D6, P6, output, expected);

        }

        Thread tstCaseThr;
        bool caseTimedOut ;
        bool caseException;

        protected override void RunOnSpecificFile(string fileName, HardniessLevel level, int timeOutInMillisec)
        {
            /* READ THE TEST CASES FROM THE SPECIFIED FILE, FOR EACH CASE DO:
             * 1) READ ITS INPUT & EXPECTED OUTPUT
             * 2) READ ITS EXPECTED TIMEOUT LIMIT (IF ANY)
             * 3) CALL THE FUNCTION ON THE GIVEN INPUT USING THREAD WITH THE GIVEN TIMEOUT 
             * 4) CHECK THE OUTPUT WITH THE EXPECTED ONE
             */

            int testCases;
            int N = 0;
            int[] D = null;
            int[] P = null;
            double output, actualResult;

            Stream s = new FileStream(fileName, FileMode.Open);
            BinaryReader br = new BinaryReader(s);

            testCases = br.ReadInt32();

            int totalCases = testCases;
            int correctCases = 0;
            int wrongCases = 0;
            int timeLimitCases = 0;
            bool readTimeFromFile = false;
            if (timeOutInMillisec == -1)
            {
                readTimeFromFile = true;
            }
            int i = 1;
            while (testCases-- > 0)
            {
                N = br.ReadInt32();
                D = new int[N];
                P = new int[N];

                for (int j = 0; j < N; j++)
                {
                    D[j] = br.ReadInt32();
                }

                for (int j = 0; j < N; j++)
                {
                    P[j] = br.ReadInt32();
                }
                actualResult = br.ReadDouble();

                //Console.WriteLine("N = {0}, Res = {1}", N, actualResult);
                output = 0;
                caseTimedOut = true;
                caseException = false;
                Stopwatch sw = null; 
                {
                    tstCaseThr = new Thread(() =>
                    {
                        try
                        {
                            sw = Stopwatch.StartNew();
                            
                            output = PROBLEM_CLASS.RequiredFunction(D, P);
                            sw.Stop();
                            //Console.WriteLine("N = {0}, time in ms = {1}", arr.Length, sw.ElapsedMilliseconds);
                        }
                        catch
                        {
                            caseException = true;
                            output = int.MinValue;
                        }
                        caseTimedOut = false;
                    });

                    if (readTimeFromFile)
                    {
                        timeOutInMillisec = br.ReadInt32();
                    }
                    /*LARGE TIMEOUT FOR SAMPLE CASES TO ENSURE CORRECTNESS ONLY*/
                    if (level == HardniessLevel.Easy)
                    {
                        timeOutInMillisec = 100; //Large Value 
                    }
                    /*=========================================================*/
                    tstCaseThr.Start();
                    tstCaseThr.Join(timeOutInMillisec);

                    Console.WriteLine($"n = {N}, time in ms = {sw.ElapsedMilliseconds}, timeOutInMillisec = {timeOutInMillisec}");
                }

                if (caseTimedOut)       //Timedout
                {
                    Console.WriteLine("Time Limit Exceeded in Case {0}.", i);
                    tstCaseThr.Abort();
                    timeLimitCases++;
                }
                else if (caseException) //Exception 
                {
                    Console.WriteLine("Exception in Case {0}.", i);
                    wrongCases++;
                }
                else if (output == actualResult)    //Passed
                {
                    Console.WriteLine("Test Case {0} Passed!", i);
                    correctCases++;
                }
                else                    //WrongAnswer
                {
                    Console.WriteLine("Wrong Answer in Case {0}.", i);
                    Console.WriteLine(" your answer = " + output + ", correct answer = " + actualResult);
                    wrongCases++;
                }

                i++;
            }
            s.Close();
            br.Close();
            Console.WriteLine();
            Console.WriteLine("# correct = {0}", correctCases);
            Console.WriteLine("# time limit = {0}", timeLimitCases);
            Console.WriteLine("# wrong = {0}", wrongCases);
            Console.WriteLine("\nFINAL EVALUATION (%) = {0}", Math.Round((float)correctCases / totalCases * 100, 0));
        }

        protected override void OnTimeOut(DateTime signalTime)
        {
        }

        /// <summary>
        /// Generate a file of test cases according to the specified params
        /// </summary>
        /// <param name="level">Easy or Hard</param>
        /// <param name="numOfCases">Required number of cases</param>
        /// <param name="includeTimeInFile">specify whether to include the expected time for each case in the file or not</param>
        /// <param name="timeFactor">factor to be multiplied by the actual time</param>
        public override void GenerateTestCases(HardniessLevel level, int numOfCases, bool includeTimeInFile = false, float timeFactor = 1)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Helper Methods
        private static void PrintCase(int [] D, int [] P, double output, double expected)
        {
            /* PRINT THE FOLLOWING
             * 1) INPUT
             * 2) EXPECTED OUTPUT
             * 3) RETURNED OUTPUT
             * 4) WHETHER IT'S CORRECT OR WRONG
             * */
            Console.WriteLine("N: {0}", D.Length);

            Console.Write("DEADLINES: ");
            for (int i = 0; i < D.Length; i++)
            {
                Console.Write(D[i] + " ");
            }
            Console.WriteLine();
            Console.Write("PROFITS: ");
            for (int i = 0; i < P.Length; i++)
            {
                Console.Write(P[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Output = " + output);
            Console.WriteLine("Expected = " + expected);
            if (output == expected)
                Console.WriteLine("CORRECT");
            else
                Console.WriteLine("WRONG");
            Console.WriteLine("=========================================");
        }

        #endregion

    }
}
