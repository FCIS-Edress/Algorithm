using System;
using System.Collections.Generic;
using System.Linq;

namespace Problem
{
	public static class PROBLEM_CLASS
	{
		public class Landmark
		{
			public int Id;
			public int X, Y;
			public bool IsInside;

			public Landmark(int id, int x, int y, bool isInside)
			{
				Id = id;
				X = x;
				Y = y;
				IsInside = isInside;
			}
        }


		#region YOUR CODE IS HERE
		//Your Code is Here:
		//==================
		/// <summary>
		/// Find the shortest path from "goerge" to any of the landmarks that is outside the Honor Stone 
		/// </summary>
		/// <param name="landmarks">list of Landmarks, each with Id, x, y, IsInside </param>
		/// <param name="trails">list of all trails, each consists of landmark1, landmark2, length</param>
		/// <param name="N">number of landmarks</param>
		/// <returns>value of the shortest path from goerge to outside </returns>
		public static int RequiredFunction(List<Landmark> landmarks, List<Tuple<int, int, int>> trails, int N)
		{
            //REMOVE THIS LINE BEFORE START CODING
            throw new NotImplementedException();
        }
        #endregion
    }

}
