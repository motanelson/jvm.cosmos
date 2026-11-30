using System;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;
using System.IO;
namespace jvm
{
    public class Kernel : Sys.Kernel
    {




        Sys.FileSystem.CosmosVFS fs;

        // Virtual machine stack
        int[] stack = new int[256];
        int sp = 0;

        // Simple bytecode program
        string[] code = new string[0];
        

        protected override void BeforeRun()
        {
            fs = new Sys.FileSystem.CosmosVFS();
            Sys.FileSystem.VFS.VFSManager.RegisterVFS(fs);


            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            
        }

        protected override void Run()
        {
            Console.Write("File name: ");
            string filename = "0:\\" + Console.ReadLine();

            if (filename == null || filename.Length == 0)
                filename = "my.asm";

            string[] lines = new string[3000];

            // Load existing file or create an empty document
            string[] lines2 = new string[0];
            if (File.Exists(filename))
            {
                string content = File.ReadAllText(filename);
                content = content.Replace("\r", "");
                string[] parts = content.Split('\n');
                lines2 = new string[parts.Length];
                string s = "";
                int Counters = 0;
                foreach (string line in parts)
                {
                    s = line.Trim();
                    if (s != "")
                    {
                        lines2[Counters] = s;

                        Counters++;
                    }
                }
            }

            code = lines2;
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