using System;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;

namespace jvm
{
    public class Kernel : Sys.Kernel
    {





        // Virtual machine stack
        int[] stack = new int[256];
        int sp = 0;

        // Simple bytecode program
        string[] code =
        {
        "BIPUSH 20",
        "BIPUSH 22",
        "IADD",
        "PRINT",
        "BIPUSH 10",
        "BIPUSH 5",
        "IMUL",
        "PRINT",
        "HALT"
    };

        protected override void BeforeRun()
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("Mini JVM - Cosmos OS 2");
            Console.WriteLine("======================");
        }

        protected override void Run()
        {
            Execute();

            Console.WriteLine();
            Console.WriteLine("Virtual machine stopped.");
            Console.WriteLine("Press a key to restart.");

            Console.ReadKey();
        }

        void Push(int value)
        {
            if (sp < stack.Length)
            {
                stack[sp] = value;
                sp++;
            }
        }

        int Pop()
        {
            if (sp > 0)
            {
                sp--;
                return stack[sp];
            }

            Console.WriteLine("Stack underflow!");
            return 0;
        }

        void Execute()
        {
            int pc = 0;

            while (pc < code.Length)
            {
                string instruction = code[pc];
                Console.WriteLine("PC " + pc + ": " + instruction);

                if (instruction == "HALT")
                {
                    Console.WriteLine("HALT instruction.");
                    break;
                }

                if (instruction.StartsWith("BIPUSH "))
                {
                    string number = instruction.Substring(7);
                    int value = int.Parse(number);
                    Push(value);
                }
                else if (instruction == "ICONST_0")
                {
                    Push(0);
                }
                else if (instruction == "ICONST_1")
                {
                    Push(1);
                }
                else if (instruction == "IADD")
                {
                    int b = Pop();
                    int a = Pop();
                    Push(a + b);
                }
                else if (instruction == "ISUB")
                {
                    int b = Pop();
                    int a = Pop();
                    Push(a - b);
                }
                else if (instruction == "IMUL")
                {
                    int b = Pop();
                    int a = Pop();
                    Push(a * b);
                }
                else if (instruction == "IDIV")
                {
                    int b = Pop();
                    int a = Pop();

                    if (b != 0)
                    {
                        Push(a / b);
                    }
                    else
                    {
                        Console.WriteLine("Division by zero!");
                    }
                }
                else if (instruction == "PRINT")
                {
                    int value = Pop();
                    Console.WriteLine("OUTPUT: " + value);
                }
                else
                {
                    Console.WriteLine("Unknown opcode!");
                    break;
                }

                pc++;
            }
        }
    }
}