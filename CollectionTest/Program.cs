using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using CollectionLibrary;

namespace CollectionTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Collection<string> c = new Collection<string>();

            c.Add("start");
            c.Add("next");
            c.Add("end");
            Console.WriteLine("count=" + c.Count);

            Console.WriteLine("data[0]=" + c[0]);
            Console.WriteLine("data[1]=" + c[1]);
            Console.WriteLine("data[2]=" + c[2]);

            for (int i = 0; i < c.Count; i++)
            {
                Console.WriteLine("Iterate " + c[i]);
            }

            Console.WriteLine("Clear Collection");
            c.Clear();
            c.Add("end");
            Console.WriteLine("data[0]=" + c[0]);
            c.Add("next");
            c.Add("start");

            Console.WriteLine("Update Collection");
            //d[1] = "to";
            c[1] = "between";

            Console.WriteLine("count=" + c.Count);
            Console.WriteLine("data[0]=" + c[0]);
            Console.WriteLine("data[1]=" + c[1]);
            Console.WriteLine("data[2]=" + c[2]);

            //Console.WriteLine("Remove[\"between\"]=" + c.Remove("between"));
            //Console.WriteLine("count=" + c.Count);
            //Console.WriteLine("data[0]=" + c[0]);
            //Console.WriteLine("data[1]=" + c[1]);

            c.RemoveAt(2);
            Console.WriteLine("RemoveAt[2]");
            foreach (string item in c)
            {
                Console.WriteLine("Enumerate " + item);
            }

            Console.WriteLine("contains[\"start\"]=" + c.Contains("start"));

            Console.WriteLine("index of [\"start\"]=" + c.IndexOf("start"));

            Console.WriteLine("--------");
            PersistentCollection<string> pc = new PersistentCollection<string>(true);

            pc.Add("start");
            pc.Add("next");
            pc.Add("end");
            Console.WriteLine("count=" + pc.Count);

            Console.WriteLine("data[0]=" + pc[0]);
            Console.WriteLine("data[1]=" + pc[1]);
            Console.WriteLine("data[2]=" + pc[2]);

            for (int i = 0; i < pc.Count; i++)
            {
                Console.WriteLine("Iterate " + pc[i]);
            }

            Console.WriteLine("Clear Collection");
            pc.Clear();
            pc.Add("end");
            Console.WriteLine("data[0]=" + pc[0]);
            pc.Add("next");
            pc.Add("start");

            Console.WriteLine("Update Collection");
            //d[1] = "to";
            pc[1] = "between";

            Console.WriteLine("count=" + pc.Count);
            Console.WriteLine("data[0]=" + pc[0]);
            Console.WriteLine("data[1]=" + pc[1]);
            Console.WriteLine("data[2]=" + pc[2]);

            //Console.WriteLine("Remove[\"between\"]=" + pc.Remove("between"));
            //Console.WriteLine("count=" + pc.Count);
            //Console.WriteLine("data[0]=" + pc[0]);
            //Console.WriteLine("data[1]=" + pc[1]);

            pc.RemoveAt(2);
            Console.WriteLine("RemoveAt[2]");

            foreach (string item in pc)
            {
                Console.WriteLine("Enumerate " + item);
            }

            Console.WriteLine("contains[\"start\"]=" + pc.Contains("start"));

            Console.WriteLine("index of [\"start\"]=" + pc.IndexOf("start"));

            Console.WriteLine("--------");

            // Test the PersistentCollection private methods

            PersistentCollection<string> ppl = new PersistentCollection<string>(true);
            object obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Create", ppl, new object[4] { ppl.Path, ppl.Name, 0, "start" });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Create", ppl, new object[4] { ppl.Path, ppl.Name, 1, "next" });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Create", ppl, new object[4] { ppl.Path, ppl.Name, 2, "end" });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Delete", ppl, new object[3] { ppl.Path, ppl.Name, 1 });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Create", ppl, new object[4] { ppl.Path, ppl.Name, 1, "next" });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Update", ppl, new object[4] { ppl.Path, ppl.Name, 1, "to" });
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Update", ppl, new object[4] { ppl.Path, ppl.Name, 1, "longer" });

            for (int i = 0; i < 3; i++)
            {
                obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Read", ppl, new object[3] { ppl.Path, ppl.Name, i });
                string s = obj.ToString();
                Console.WriteLine(s);
            }
            obj = RunInstanceMethod(typeof(CollectionLibrary.PersistentCollection<string>), "Close", ppl, null);

        }


        public static object RunStaticMethod(System.Type t, string strMethod, object[] aobjParams)
        {
            BindingFlags eFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            return RunMethod(t, strMethod, null, aobjParams, eFlags);
        }

        public static object RunInstanceMethod(System.Type t, string strMethod, object objInstance, object[] aobjParams)
        {
            BindingFlags eFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            return RunMethod(t, strMethod, objInstance, aobjParams, eFlags);
        }

        private static object RunMethod(System.Type t, string strMethod, object objInstance, object[] aobjParams, BindingFlags eFlags)
        {
            MethodInfo m;
            try
            {
                m = t.GetMethod(strMethod, eFlags);
                if (m == null)
                {
                    throw new ArgumentException("There is no method '" + strMethod + "' for type '" + t.ToString() + "'.");
                }

                object objRet = m.Invoke(objInstance, aobjParams);
                return objRet;
            }
            catch
            {
                throw;
            }
        }

    }
}
