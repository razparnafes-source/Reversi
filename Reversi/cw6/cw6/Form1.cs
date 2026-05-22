using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace cw6
{
    public partial class Form1 : Form
    {
        int howmanytot;
        int howmany;
        bool didithappen;
        int x;
        int y;
        int iA;
        int jA;
        int a = 0;
        bool isnear = false;
        int v = -1, h = -1, direction = 1;//v=vertical, h =horisontal
        int bk;
        int ck;
        int turnskipr = 0;
        int turnskipb = 0;
        int[] prev;
        int turn = 0;
        Button[,] b;
        int[,] intarray;
        int movesk = 0;
        private int comparearrays(int[,] array1, int[,] array2)//
        {
            bool equals = true;//starts out as if they are equal
            for (int i = 1; i < b.GetLength(1) - 1; i++)
            {
                for (int j = 1; j < b.GetLength(1) - 1; j++)
                {
                    if (array1[i, j] != array2[i, j])//if something isnt equal it isnt equal anymore
                    {
                        equals = false;
                    }
                }
            }
            if (equals == false)
            { return -1; }

            else { return 1; }
        }
        private void clearararay()//
        {
            for (int i = 0; i < b.GetLength(0); i++)
            {
                for (int j = 0; j < b.GetLength(0); j++)
                {
                    b[i, j].BackColor = Color.White;//turns everything white
                    intarray[i, j] = 0;
                }
            }
            b[b.GetLength(1) / 2, b.GetLength(0) / 2].BackColor = Color.Blue;//colors begininng
            intarray[b.GetLength(1) / 2, b.GetLength(0) / 2] = 1;
            b[(b.GetLength(1) / 2) - 1, b.GetLength(0) / 2].BackColor = Color.Red;
            intarray[(b.GetLength(1) / 2) - 1, b.GetLength(0) / 2] = 2;
            b[b.GetLength(1) / 2, (b.GetLength(0) / 2) - 1].BackColor = Color.Red;
            intarray[b.GetLength(1) / 2, (b.GetLength(0) / 2) - 1] = 2;
            b[(b.GetLength(1) / 2) - 1, (b.GetLength(0) / 2) - 1].BackColor = Color.Blue;
            intarray[(b.GetLength(1) / 2) - 1, (b.GetLength(0) / 2) - 1] = 1;
        }
        private void makemoveforai(int v, int h, int d, int a, int howmany, int howmanytot, bool didithappen, bool isnear)//gets coordinats, does move
        {
            for (int shura = 0; shura < b.GetLength(0); shura++)
            {
                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                {
                    if (b[shura, amuda].BackColor == Color.Red)
                    {
                        ck++;
                    }
                    if (b[shura, amuda].BackColor == Color.Blue)
                    {
                        bk++;

                    }
                    label2.Text = ("red: " + ck);//this loop says how many of each color there are and then puts it on the lables
                    label3.Text = ("blue: " + bk);
                }

            }
            int x; int y;

            int[] retarray = whatmovesarethereblue(intarray);
            if (retarray[0] == -1)//-1 means there are no possible moves
            {
                turn--;
                turnskipb++;
                if (turn % 2 == 1)
                {
                    label1.Text = ("Blue's turn");
                }
                else
                {
                    label1.Text = ("Red's turn");
                }
                if (turnskipb + turnskipr == 2)// if both players got their turns skipped it checks for winners
                {
                    if (bk > ck)
                    {
                        MessageBox.Show("blue wins");
                        pictureBox1.Size = panel1.Size;
                        pictureBox1.Visible = true;
                        this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                    if (bk < ck)
                    {
                        MessageBox.Show("red wins");
                        pictureBox1.Size = panel1.Size;
                        pictureBox1.Visible = true;
                        this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                }
                else MessageBox.Show("A turn was skipped"); turn--; 
            }
            else
            {
                #region move
                int xai = retarray[0];
                int yai = retarray[1];
                b[xai, yai].BackColor = Color.Blue;
                intarray[xai, yai] = 1;
                //these loops check to see if theres any of the second color near the coordinate of the turn
                for (; v < 2; v++, d++)//this loop is on h = -1, v grows. so left side of tile all three directions 
                {
                    x = xai; y = yai;
                    if ((xai + h > -1) && (xai + h < b.GetLength(1) - 1) && (yai + v > -1) && (yai + v < b.GetLength(1) - 1) && (b[xai + h, yai + v].BackColor != b[xai, yai].BackColor) && (b[xai + h, yai + v].BackColor != Color.White))//not edges and near isnt white or my color
                    {
                        isnear = true;
                        y = y + v;//v and h symbolise direction, they can be 0, 1, -1 in any combination
                        x = x + h;
                        howmany = flipcopyboard(xai, yai, d, intarray);//how many there are to color in that direction
                        while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)//colors them
                        {
                            b[x, y].BackColor = b[xai, yai].BackColor;
                            intarray[x, y] = intarray[xai, yai];
                            y = y + v;
                            x = x + h;
                            a++;
                            didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;//how many did it color in total
                }
                a = 0;
                y = yai;
                x = xai;
                v--;
                h++;
                for (; h < 2; d++, h++)//v=1, h grows except -1. so down side of tile, but not the one on the left cuz it was already done.
                {
                    x = xai; y = yai;
                    if ((xai + h > -1) && (xai + h < b.GetLength(1) - 1) && (yai + v > -1) && (yai + v < b.GetLength(1) - 1) && (b[xai + h, yai + v].BackColor != b[xai, yai].BackColor) && (b[xai + h, yai + v].BackColor != Color.White))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(xai, yai, d, intarray);
                        while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                        {
                            b[x, y].BackColor = b[xai, yai].BackColor; intarray[x, y] = intarray[xai, yai];
                            y = y + v; x = x + h; a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                a = 0;
                y = yai;
                x = xai;
                h--;
                v--;
                for (; v > -2; d++, v--)//h=1,v decs except 1. so right side of tile except the lower one that was already done.
                {
                    x = xai; y = yai;
                    if ((xai + h > -1) && (xai + h < b.GetLength(1) - 1) && (yai + v > -1) && (yai + v < b.GetLength(1) - 1) && (b[xai + h, yai + v].BackColor != b[xai, yai].BackColor) && (b[xai + h, yai + v].BackColor != Color.White))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(xai, yai, d, intarray);
                        while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                        {
                            b[x, y].BackColor = b[xai, yai].BackColor; intarray[x, y] = intarray[xai, yai];
                            y = y + v;
                            x = x + h;
                            a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                a = 0;
                y = yai;
                x = xai;
                v++;
                h--;
                for (; h > -1; d++, h--)//v=-1, h=1. the tile above, everything else was already done.
                {
                    x = xai; y = yai;
                    if ((xai + h > -1) && (xai + h < b.GetLength(1) - 1) && (yai + v > -1) && (yai + v < b.GetLength(1) - 1) && (b[xai + h, yai + v].BackColor != b[xai, yai].BackColor) && (b[xai + h, yai + v].BackColor != Color.White))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(xai, yai, d, intarray);
                        while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                        {
                            b[x, y].BackColor = b[xai, yai].BackColor; intarray[x, y] = intarray[xai, yai];
                            y = y + v;
                            x = x + h;
                            a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                if (howmanytot == 0)//if it didnt color the tile returns to its original color
                {
                    turn--;
                    b[xai, yai].BackColor = Color.White;
                    intarray[xai, yai] = 0;
                }
                #endregion
            }
        }
        private int[,] color(int i, int j, int[,] originboard)//does move only on int and not on buttons, returns colored array
        {
            int[,] copyBoard = new int[originboard.GetLength(0), originboard.GetLength(1)];
            for (int shura = 0; shura < b.GetLength(1); shura++)
            {
                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                {
                    copyBoard[shura, amuda] = originboard[shura, amuda];// makes anoter board so it wont change the original
                }
            }
            if (copyBoard[i, j] == 0)
            {
                if (turn % 2 == 1)// according to turn
                {
                    copyBoard[i, j] = 1;
                }
                else { copyBoard[i, j] = 2; }
                howmanytot = 0;
                int howmany = 0;
                didithappen = false;
                int x = i;
                int y = j;
                int a = 0;
                bool isnear = false;
                int v = -1, h = -1, direction = 1;
                //specific explenation on these loops is in makemoveforai
                #region move
                for (; v < 2; v++, direction++)
                {
                    x = i; y = j;
                    if ((i + h > -1) && (i + h < b.GetLength(1) - 1) && (j + v > -1) && (j + v < b.GetLength(1) - 1) && (copyBoard[i + h, j + v] != copyBoard[i, j]) && (copyBoard[i + h, j + v] != 0))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(i, j, direction, copyBoard);
                        while (y > 0 && x > 0 && y < b.GetLength(1) - 1 && x < b.GetLength(1) - 1 && a < howmany)
                        {
                            copyBoard[x, y] = copyBoard[i, j];
                            y = y + v;
                            x = x + h;
                            a++;
                            didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                a = 0;
                y = j;
                x = i;
                v--;
                h++;
                for (; h < 2; direction++, h++)
                {
                    x = i; y = j;
                    if (i + h > -1 && i + h < b.GetLength(1) - 1 && j + v > -1 && j + v < b.GetLength(1) - 1 && (copyBoard[i + h, j + v] != copyBoard[i, j]) && (copyBoard[i + h, j + v] != 0))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(i, j, direction, copyBoard);
                        while (y > 0 && x > 0 && y < b.GetLength(1) - 1 && x < b.GetLength(1) - 1 && a < howmany)
                        {
                            copyBoard[x, y] = copyBoard[i, j];
                            y = y + v;
                            x = x + h;
                            a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                a = 0;
                y = j;
                x = i;
                h--;
                v--;
                for (; v > -2; direction++, v--)
                {
                    x = i; y = j;
                    if (i + h > -1 && i + h < b.GetLength(1) - 1 && j + v > -1 && j + v < b.GetLength(1) - 1 && (copyBoard[i + h, j + v] != copyBoard[i, j]) && (copyBoard[i + h, j + v] != 0))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(i, j, direction, copyBoard);
                        while (y > 0 && x > 0 && y < b.GetLength(1) - 1 && x < b.GetLength(1) - 1 && a < howmany)
                        {
                            copyBoard[x, y] = copyBoard[i, j];
                            y = y + v;
                            x = x + h;
                            a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                a = 0;
                y = j;
                x = i;
                v++;
                h--;
                for (; h > -1; direction++, h--)
                {
                    x = i; y = j;
                    if (i + h > -1 && i + h < b.GetLength(1) - 1 && j + v > -1 && j + v < b.GetLength(1) - 1 && (copyBoard[i + h, j + v] != copyBoard[i, j]) && (copyBoard[i + h, j + v] != 0))
                    {
                        isnear = true;
                        y = y + v;
                        x = x + h;
                        howmany = flipcopyboard(i, j, direction, copyBoard);
                        while (y > 0 && x > 0 && y < b.GetLength(1) - 1 && x < b.GetLength(1) - 1 && a < howmany)
                        {
                            copyBoard[x, y] = copyBoard[i, j];
                            y = y + v;
                            x = x + h;
                            a++; didithappen = true;
                        }
                        a = 0;
                    }
                    howmanytot = howmanytot + howmany;
                }
                if (howmanytot == 0)
                {
                    copyBoard[i, j] = 0;
                }
                #endregion
            }
            return copyBoard;
        }
        private int[] whatmovesaretherered(int[,] originboard)//for hint
        {
            #region definitions
            bool didithappen = false;
            int[,] copyBoard = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardA = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardB = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardC = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardD = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[] retArray = new int[2];
            int[] maarach = new int[2];
            retArray[0] = 0;
            retArray[1] = 0;
            int[] scorenow = new int[3];
            scorenow[0] = 0;
            scorenow[1] = 0;
            scorenow[2] = 0;
            int[] scorenowC = new int[3];
            scorenowC[0] = 0;
            scorenowC[1] = 0;
            scorenowC[2] = 0;
            int[] scorenowA = new int[3];
            scorenowA[0] = 0;
            scorenowA[1] = 0;
            scorenowA[2] = 0;
            int[] scorenowB = new int[3];
            scorenowB[0] = 0;
            scorenowB[1] = 0;
            scorenowB[2] = 0;
            int[] prev = new int[3];
            int[] prevA = new int[3];
            int[] prevB = new int[3];
            int[] prevC = new int[3];
            #endregion
            prev[0] = 10000000;
            prev[1] = 0;
            prev[2] = 0;
            for (int i = 1; i < b.GetLength(1) - 1; i++)
            {
                for (int j = 1; j < b.GetLength(1) - 1; j++)
                {
                    for (int shura = 0; shura < b.GetLength(1); shura++)
                    {
                        for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                        {
                            copyBoard[shura, amuda] = originboard[shura, amuda];//replaces board
                        }
                    }

                    copyBoard = color(i, j, originboard);//move

                    if (comparearrays(copyBoard, originboard) == -1)
                    {
                        didithappen = true;
                    }
                    else { didithappen = false; }
                    if (didithappen == true)//if it did something
                    {
                        prevA[0] = -1000000;
                        prevA[1] = 0;
                        prevA[2] = 0;
                        int sdidnothappensorry = prevA[0];

                        turn++;
                        #region turn1
                        for (int iA = 1; iA < b.GetLength(1) - 1; iA++)
                        {
                            for (int jA = 1; jA < b.GetLength(1) - 1; jA++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardA[shura, amuda] = copyBoard[shura, amuda];
                                    }
                                }

                                copyBoardA = color(iA, jA, copyBoard);
                                if (comparearrays(copyBoardA, copyBoard) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false; }
                                if (didithappen == true)
                                {
                                    prevB[0] = 1000000;
                                    prevB[1] = 0;
                                    prevB[2] = 0;

                                    turn++;
                                    #region turn2
                                    for (int iB = 1; iB < b.GetLength(1) - 1; iB++)
                                    {
                                        for (int jB = 1; jB < b.GetLength(1) - 1; jB++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                                }
                                            }

                                            copyBoardB = color(iB, jB, copyBoardA);
                                            if (comparearrays(copyBoardB, copyBoardA) == -1)
                                            {
                                                didithappen = true;
                                            }
                                            else { didithappen = false; }
                                            if (didithappen == true)
                                            {
                                                prevC[0] = -10000000;
                                                prevC[1] = 0;
                                                prevC[2] = 0;

                                                turn++;
                                                #region turn3
                                                for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                                                {
                                                    for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                                                    {
                                                        for (int shura = 0; shura < b.GetLength(1); shura++)
                                                        {
                                                            for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                            {
                                                                copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                            }
                                                        }

                                                        copyBoardC = color(iC, jC, copyBoardB);
                                                        if (comparearrays(copyBoardB, copyBoardC) == -1)
                                                        {
                                                            didithappen = true;
                                                        }
                                                        else { didithappen = false; }
                                                        if (didithappen == true)
                                                        {
                                                            scorenowC[0] = score(copyBoardC);
                                                            scorenowC[1] = iC;
                                                            scorenowC[2] = jC;
                                                            if (copyBoardC[iC, jC] == 1)
                                                            {
                                                                if (scorenowC[0] > prevC[0])
                                                                {
                                                                    prevC[0] = scorenowC[0];
                                                                    prevC[1] = scorenowC[1];
                                                                    prevC[2] = scorenowC[2];
                                                                }
                                                            }
                                                            else if (copyBoardC[iC, jC] == 2)
                                                            {
                                                                if (scorenowC[0] < prevC[0])
                                                                {
                                                                    prevC[0] = scorenowC[0];
                                                                    prevC[1] = scorenowC[1];
                                                                    prevC[2] = scorenowC[2];
                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                                #endregion turn3

                                                copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                                                turn--;

                                                scorenowB[0] = score(copyBoardC);
                                                scorenowB[1] = iB;
                                                scorenowB[2] = jB;
                                                if (copyBoardC[iB, jB] == 1)
                                                {
                                                    if (scorenowB[0] > prevB[0])
                                                    {
                                                        prevB[0] = scorenowB[0];
                                                        prevB[1] = scorenowB[1];
                                                        prevB[2] = scorenowB[2];
                                                    }
                                                }
                                                else if (copyBoardC[iB, jB] == 2)
                                                {
                                                    if (scorenowB[0] < prevB[0])
                                                    {
                                                        prevB[0] = scorenowB[0];
                                                        prevB[1] = scorenowB[1];
                                                        prevB[2] = scorenowB[2];
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    #endregion turn2

                                    copyBoardB = color(prevB[1], prevB[2], copyBoardA);
                                    turn--;

                                    scorenowA[0] = score(copyBoardB);
                                    scorenowA[1] = iA;
                                    scorenowA[2] = jA;
                                    if (copyBoardB[iA, jA] == 1)
                                    {
                                        if (scorenowA[0] > prevA[0])
                                        {
                                            prevA[0] = scorenowA[0];
                                            prevA[1] = scorenowA[1];
                                            prevA[2] = scorenowA[2];
                                        }
                                    }
                                    else if (copyBoardB[iA, jA] == 2)
                                    {
                                        if (scorenowA[0] < prevA[0])
                                        {
                                            prevA[0] = scorenowA[0];
                                            prevA[1] = scorenowA[1];
                                            prevA[2] = scorenowA[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn1

                        copyBoardA = color(prevA[1], prevA[2], copyBoard);
                        turn--;
                        prevB[0] = 1000000;
                        prevB[1] = 0;
                        prevB[2] = 0;

                        turn++;
                        #region turn2
                        for (int iB = 1; iB < b.GetLength(1) - 1; iB++)
                        {
                            for (int jB = 1; jB < b.GetLength(1) - 1; jB++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                    }
                                }

                                copyBoardB = color(iB, jB, copyBoardA);
                                if (comparearrays(copyBoardB, copyBoardA) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false; }
                                if (didithappen == true)
                                {
                                    prevC[0] = -10000000;
                                    prevC[1] = 0;
                                    prevC[2] = 0;

                                    turn++;
                                    #region turn3
                                    for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                                    {
                                        for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                }
                                            }

                                            copyBoardC = color(iC, jC, copyBoardB);
                                            if (comparearrays(copyBoardB, copyBoardC) == -1)
                                            {
                                                didithappen = true;
                                            }
                                            else { didithappen = false; }
                                            if (didithappen == true)
                                            {
                                                scorenowC[0] = score(copyBoardC);
                                                scorenowC[1] = iC;
                                                scorenowC[2] = jC;
                                                if (copyBoardC[iC, jC] == 1)
                                                {
                                                    if (scorenowC[0] > prevC[0])
                                                    {
                                                        prevC[0] = scorenowC[0];
                                                        prevC[1] = scorenowC[1];
                                                        prevC[2] = scorenowC[2];
                                                    }
                                                }
                                                else if (copyBoardC[iC, jC] == 2)
                                                {
                                                    if (scorenowC[0] < prevC[0])
                                                    {
                                                        prevC[0] = scorenowC[0];
                                                        prevC[1] = scorenowC[1];
                                                        prevC[2] = scorenowC[2];
                                                    }
                                                }
                                            }

                                        }
                                    }
                                    #endregion turn3

                                    copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                                    turn--;

                                    scorenowB[0] = score(copyBoardC);
                                    scorenowB[1] = iB;
                                    scorenowB[2] = jB;
                                    if (copyBoardC[iB, jB] == 1)
                                    {
                                        if (scorenowB[0] > prevB[0])
                                        {
                                            prevB[0] = scorenowB[0];
                                            prevB[1] = scorenowB[1];
                                            prevB[2] = scorenowB[2];
                                        }
                                    }
                                    else if (copyBoardC[iB, jB] == 2)
                                    {
                                        if (scorenowB[0] < prevB[0])
                                        {
                                            prevB[0] = scorenowB[0];
                                            prevB[1] = scorenowB[1];
                                            prevB[2] = scorenowB[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn2

                        copyBoardB = color(prevB[1], prevB[2], copyBoardA);
                        turn--;
                        prevC[0] = -10000000;
                        prevC[1] = 0;
                        prevC[2] = 0;

                        turn++;
                        #region turn3
                        for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                        {
                            for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                    }
                                }

                                copyBoardC = color(iC, jC, copyBoardB);
                                if (comparearrays(copyBoardB, copyBoardC) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false; }
                                if (didithappen == true)
                                {
                                    scorenowC[0] = score(copyBoardC);
                                    scorenowC[1] = iC;
                                    scorenowC[2] = jC;
                                    if (copyBoardC[iC, jC] == 1)
                                    {
                                        if (scorenowC[0] > prevC[0])
                                        {
                                            prevC[0] = scorenowC[0];
                                            prevC[1] = scorenowC[1];
                                            prevC[2] = scorenowC[2];
                                        }
                                    }
                                    else if (copyBoardC[iC, jC] == 2)
                                    {
                                        if (scorenowC[0] < prevC[0])
                                        {
                                            prevC[0] = scorenowC[0];
                                            prevC[1] = scorenowC[1];
                                            prevC[2] = scorenowC[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn3

                        copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                        turn--;

                        //here i check whats the best blue move and do it
                        // than check best red move and do it

                        //than all blue moves on this board i score and this will be the score
                        scorenow[0] = score(copyBoardC);
                        scorenow[1] = i;
                        scorenow[2] = j;
                        if (copyBoard[i, j] == 1)
                        {
                            if (scorenow[0] > prev[0])
                            {
                                prev[0] = scorenow[0];
                                prev[1] = scorenow[1];
                                prev[2] = scorenow[2];
                            }
                        }
                        else if (copyBoard[i, j] == 2)
                        {
                            if (scorenow[0] < prev[0])
                            {
                                prev[0] = scorenow[0];
                                prev[1] = scorenow[1];
                                prev[2] = scorenow[2];
                            }
                        }
                    }
                }
            }
            if (prev[1] == 0)
            {
                retArray[0] = -1;
                retArray[1] = -1;
            }
            else
            {
                retArray[0] = prev[1];
                retArray[1] = prev[2];
            }


            return retArray;
        }
        private int[] whatmovesarethereblue(int[,] originboard)
        {
            #region definitions
            bool didithappen = false;
            int[,] copyBoard = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardA = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardB = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardC = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardD = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[] retArray = new int[2];
            int[] maarach = new int[2];
            retArray[0] = 0;
            retArray[1] = 0;
            int[] scorenow = new int[3];
            scorenow[0] = 0;
            scorenow[1] = 0;
            scorenow[2] = 0;
            int[] scorenowC = new int[3];
            scorenowC[0] = 0;
            scorenowC[1] = 0;
            scorenowC[2] = 0;
            int[] scorenowA = new int[3];
            scorenowA[0] = 0;
            scorenowA[1] = 0;
            scorenowA[2] = 0;
            int[] scorenowB = new int[3];
            scorenowB[0] = 0;
            scorenowB[1] = 0;
            scorenowB[2] = 0;
            int[] prev = new int[3];
            int[] prevA = new int[3];
            int[] prevB = new int[3];
            int[] prevC = new int[3];
            #endregion
            prev[0] = -10000000;
            prev[1] = 0;
            prev[2] = 0;
            for (int i = 1; i < b.GetLength(1) - 1; i++)
            {
                for (int j = 1; j < b.GetLength(1) - 1; j++)
                {
                    for (int shura = 0; shura < b.GetLength(1); shura++)
                    {
                        for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                        {
                            copyBoard[shura, amuda] = originboard[shura, amuda];//replaces board
                        }
                    }

                    copyBoard = color(i, j, originboard);//move

                    if (comparearrays(copyBoard, originboard) == -1)
                    {
                        didithappen = true;
                    }
                    else { didithappen = false; }
                    if (didithappen == true)//if it did something
                    {
                        prevA[0] = 1000000;
                        prevA[1] = 0;
                        prevA[2] = 0;
                        int sdidnothappensorry = prevA[0];

                        turn++;
                        #region turn1
                        for (int iA = 1; iA < b.GetLength(1) - 1; iA++)
                        {
                            for (int jA = 1; jA < b.GetLength(1) - 1; jA++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardA[shura, amuda] = copyBoard[shura, amuda];
                                    }
                                }

                                copyBoardA = color(iA, jA, copyBoard);
                                if (comparearrays(copyBoardA, copyBoard) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false;}
                                if (didithappen==true)
                                {
                                    prevB[0] = -1000000;
                                    prevB[1] = 0;
                                    prevB[2] = 0;

                                    turn++;
                                    #region turn2
                                    for (int iB = 1; iB < b.GetLength(1) - 1; iB++)
                                    {
                                        for (int jB = 1; jB < b.GetLength(1) - 1; jB++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                                }
                                            }

                                            copyBoardB = color(iB, jB, copyBoardA);
                                            if (comparearrays(copyBoardB, copyBoardA) == -1)
                                            {
                                                didithappen = true;
                                            }
                                            else { didithappen = false; }
                                            if (didithappen == true)
                                            {
                                                prevC[0] = 10000000;
                                                prevC[1] = 0;
                                                prevC[2] = 0;

                                                turn++;
                                                #region turn3
                                                for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                                                {
                                                    for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                                                    {
                                                        for (int shura = 0; shura < b.GetLength(1); shura++)
                                                        {
                                                            for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                            {
                                                                copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                            }
                                                        }

                                                        copyBoardC = color(iC, jC, copyBoardB);
                                                        if (comparearrays(copyBoardB, copyBoardC) == -1)
                                                        {
                                                            didithappen = true;
                                                        }
                                                        else { didithappen = false; }
                                                        if (didithappen == true)
                                                        {
                                                            scorenowC[0] = score(copyBoardC);
                                                            scorenowC[1] = iC;
                                                            scorenowC[2] = jC;
                                                            if (copyBoardC[iC, jC] == 1)
                                                            {
                                                                if (scorenowC[0] > prevC[0])
                                                                {
                                                                    prevC[0] = scorenowC[0];
                                                                    prevC[1] = scorenowC[1];
                                                                    prevC[2] = scorenowC[2];
                                                                }
                                                            }
                                                            else if (copyBoardC[iC, jC] == 2)
                                                            {
                                                                if (scorenowC[0] < prevC[0])
                                                                {
                                                                    prevC[0] = scorenowC[0];
                                                                    prevC[1] = scorenowC[1];
                                                                    prevC[2] = scorenowC[2];
                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                                #endregion turn3
                                              
                                                copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                                                turn--;

                                                scorenowB[0] = score(copyBoardC);
                                                scorenowB[1] = iB;
                                                scorenowB[2] = jB;
                                                if (copyBoardC[iB, jB] == 1)
                                                {
                                                    if (scorenowB[0] > prevB[0])
                                                    {
                                                        prevB[0] = scorenowB[0];
                                                        prevB[1] = scorenowB[1];
                                                        prevB[2] = scorenowB[2];
                                                    }
                                                }
                                                else if (copyBoardC[iB, jB] == 2)
                                                {
                                                    if (scorenowB[0] < prevB[0])
                                                    {
                                                        prevB[0] = scorenowB[0];
                                                        prevB[1] = scorenowB[1];
                                                        prevB[2] = scorenowB[2];
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    #endregion turn2
                                   
                                    copyBoardB = color(prevB[1], prevB[2], copyBoardA);
                                    turn--;

                                    scorenowA[0] = score(copyBoardB);
                                    scorenowA[1] = iA;
                                    scorenowA[2] = jA;
                                    if (copyBoardB[iA, jA] == 1)
                                    {
                                        if (scorenowA[0] > prevA[0])
                                        {
                                            prevA[0] = scorenowA[0];
                                            prevA[1] = scorenowA[1];
                                            prevA[2] = scorenowA[2];
                                        }
                                    }
                                    else if (copyBoardB[iA, jA] == 2)
                                    {
                                        if (scorenowA[0] < prevA[0])
                                        {
                                            prevA[0] = scorenowA[0];
                                            prevA[1] = scorenowA[1];
                                            prevA[2] = scorenowA[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn1
                        
                        copyBoardA = color(prevA[1], prevA[2], copyBoard);
                        turn--;
                        prevB[0] = -1000000;
                        prevB[1] = 0;
                        prevB[2] = 0;

                        turn++;
                        #region turn2
                        for (int iB = 1; iB < b.GetLength(1) - 1; iB++)
                        {
                            for (int jB = 1; jB < b.GetLength(1) - 1; jB++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                    }
                                }

                                copyBoardB = color(iB, jB, copyBoardA);
                                if (comparearrays(copyBoardB, copyBoardA) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false; }
                                if (didithappen == true)
                                {
                                    prevC[0] = 10000000;
                                    prevC[1] = 0;
                                    prevC[2] = 0;

                                    turn++;
                                    #region turn3
                                    for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                                    {
                                        for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                }
                                            }

                                            copyBoardC = color(iC, jC, copyBoardB);
                                            if (comparearrays(copyBoardB, copyBoardC) == -1)
                                            {
                                                didithappen = true;
                                            }
                                            else { didithappen = false; }
                                            if (didithappen == true)
                                            {
                                                scorenowC[0] = score(copyBoardC);
                                                scorenowC[1] = iC;
                                                scorenowC[2] = jC;
                                                if (copyBoardC[iC, jC] == 1)
                                                {
                                                    if (scorenowC[0] > prevC[0])
                                                    {
                                                        prevC[0] = scorenowC[0];
                                                        prevC[1] = scorenowC[1];
                                                        prevC[2] = scorenowC[2];
                                                    }
                                                }
                                                else if (copyBoardC[iC, jC] == 2)
                                                {
                                                    if (scorenowC[0] < prevC[0])
                                                    {
                                                        prevC[0] = scorenowC[0];
                                                        prevC[1] = scorenowC[1];
                                                        prevC[2] = scorenowC[2];
                                                    }
                                                }
                                            }

                                        }
                                    }
                                    #endregion turn3

                                    copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                                    turn--;

                                    scorenowB[0] = score(copyBoardC);
                                    scorenowB[1] = iB;
                                    scorenowB[2] = jB;
                                    if (copyBoardC[iB, jB] == 1)
                                    {
                                        if (scorenowB[0] > prevB[0])
                                        {
                                            prevB[0] = scorenowB[0];
                                            prevB[1] = scorenowB[1];
                                            prevB[2] = scorenowB[2];
                                        }
                                    }
                                    else if (copyBoardC[iB, jB] == 2)
                                    {
                                        if (scorenowB[0] < prevB[0])
                                        {
                                            prevB[0] = scorenowB[0];
                                            prevB[1] = scorenowB[1];
                                            prevB[2] = scorenowB[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn2

                        copyBoardB = color(prevB[1], prevB[2], copyBoardA);
                        turn--;
                        prevC[0] = 10000000;
                        prevC[1] = 0;
                        prevC[2] = 0;

                        turn++;
                        #region turn3
                        for (int iC = 1; iC < b.GetLength(1) - 1; iC++)
                        {
                            for (int jC = 1; jC < b.GetLength(1) - 1; jC++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                    }
                                }

                                copyBoardC = color(iC, jC, copyBoardB);
                                if (comparearrays(copyBoardB, copyBoardC) == -1)
                                {
                                    didithappen = true;
                                }
                                else { didithappen = false; }
                                if (didithappen == true)
                                {
                                    scorenowC[0] = score(copyBoardC);
                                    scorenowC[1] = iC;
                                    scorenowC[2] = jC;
                                    if (copyBoardC[iC, jC] == 1)
                                    {
                                        if (scorenowC[0] > prevC[0])
                                        {
                                            prevC[0] = scorenowC[0];
                                            prevC[1] = scorenowC[1];
                                            prevC[2] = scorenowC[2];
                                        }
                                    }
                                    else if (copyBoardC[iC, jC] == 2)
                                    {
                                        if (scorenowC[0] < prevC[0])
                                        {
                                            prevC[0] = scorenowC[0];
                                            prevC[1] = scorenowC[1];
                                            prevC[2] = scorenowC[2];
                                        }
                                    }
                                }

                            }
                        }
                        #endregion turn3

                        copyBoardC = color(prevC[1], prevC[2], copyBoardB);
                        turn--;

                        //here i check whats the best blue move and do it
                        // than check best red move and do it

                        //than all blue moves on this board i score and this will be the score
                        scorenow[0] = score(copyBoardC);
                        scorenow[1] = i;
                        scorenow[2] = j;
                        if (copyBoard[i, j] == 1)
                        {
                            if (scorenow[0] > prev[0])
                            {
                                prev[0] = scorenow[0];
                                prev[1] = scorenow[1];
                                prev[2] = scorenow[2];
                            }
                        }
                        else if (copyBoard[i, j] == 2)
                        {
                            if (scorenow[0] < prev[0])
                            {
                                prev[0] = scorenow[0];
                                prev[1] = scorenow[1];
                                prev[2] = scorenow[2];
                            }
                        }
                    }
                }
            }
            if (prev[1] == 0)
            {
                retArray[0] = -1;
                retArray[1] = -1;
            }
            else
            {
                retArray[0] = prev[1];
                retArray[1] = prev[2];
            }


            return retArray;
        }
        private int flipcopyboard(int i, int j, int d, int[,] copyBoard)//checks how many tiles there are to color in a specific direction
        {
            int x = i;
            int y = j;
            int c = 1;// c is counting how many there are to color
            if (d == 1)//diagonally to up and left
            {
                y--;
                x--;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && y != 0 && x != 0)//while its not the same color as me and also not white and not edge
                {
                    x--;
                    y--;
                    c++;
                }
                if (copyBoard[x, y] != 0)//if the last one isnt white
                {
                    return (c);
                }

            }
            x = i;
            y = j;
            c = 0;
            if (d == 2)//<<
            {
                x--;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && x != 0)
                {
                    x--;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 3)//diagonally to down and left
            {
                y++;
                x--;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && x != 0 && y != b.GetLength(1) - 1)
                {
                    y++;
                    x--;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 4)//down
            {
                y++;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && y != b.GetLength(1) - 1)
                {
                    y++;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 5)//diagonally to down and right
            {
                y++;
                x++;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && x != b.GetLength(1) - 1 && y != b.GetLength(1) - 1)
                {
                    y++;
                    x++;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 6)//>>
            {
                x++;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && x != b.GetLength(1) - 1)
                {
                    x++;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 7)//diagonally to up and right
            {
                y--;
                x++;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && x != b.GetLength(1) - 1 && y != 0)
                {
                    y--;
                    x++;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            x = i;
            y = j;
            c = 0;
            if (d == 8)//^^
            {
                y--;
                while (copyBoard[x, y] != copyBoard[i, j] && copyBoard[x, y] != 0 && y != 0)
                {
                    y--;
                    c++;
                }
                if (copyBoard[x, y] != 0)
                {
                    return (c);
                }
            }
            return (0);//if there was nothing to color
        }
        private int score(int[,] board)//scores board
        {//1=blue,2=red,blue=AI
            int score = 0;
            int i, j;
            for (i = 1; i < board.GetLength(0) - 1; i++)
                for (j = 1; j < board.GetLength(1) - 1; j++)
                {
                    if (board[i, j] == 1)
                    {
                        score++;
                        if (i == board.GetLength(0) - 2)//edge is 2
                        {
                            score = score + 2;
                            if (j == 1)
                            {
                                score = score + 3;//corner is 5
                            }
                            if (j == board.GetLength(0) - 2)
                            {
                                score = score + 3;
                            }
                        }
                        if (i == 1)//edge is 2
                        {
                            score = score + 2;
                            if (j == 1)//corner is five
                            {
                                score = score + 3;
                            }
                            if (j == board.GetLength(0) - 2)
                            {
                                score = score + 3;
                            }
                        }
                        if (j == board.GetLength(0) - 2)//edge is 2
                        {
                            score = score + 2;
                        }
                        if (j == 1)
                        {
                            score = score + 2;
                        }
                    }
                    if (board[i, j] == 2)//the more other color there are the less score ther is
                    {
                        score--;
                        if (i == board.GetLength(0) - 2)//also edges and corners are more
                        {
                            score = score - 2;
                            if (j == 1)
                            {
                                score = score - 3;
                            }
                            if (j == board.GetLength(0) - 2)
                            {
                                score = score - 3;
                            }
                        }
                        if (i == 1)
                        {
                            score = score - 2;
                            if (j == 1)
                            {
                                score = score - 3;
                            }
                            if (j == board.GetLength(0) - 2)
                            {
                                score = score - 3;
                            }
                        }
                        if (j == board.GetLength(0) - 2)
                        {
                            score = score - 2;
                        }
                        if (j == 1)
                        {
                            score = score - 2;
                        }
                    }
                }
            return score;
        }
        public Form1()//nothing i care about
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)//creates board
        {
            if (textBox1.Text == "dancing panda")//easter egg that turns the screen into dancing pandas
            {
                this.Location = new Point(0, 0);
                this.Size = Screen.PrimaryScreen.WorkingArea.Size;
                pictureBox1.Size = this.Size;
                pictureBox1.Visible = true;
                this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            else//not dancing panda
            {
                if (int.Parse(textBox1.Text) % 2 == 0)//size that was entered is divided by 2
                {
                    string s = textBox1.Text;
                    int q = int.Parse(s);
                    b = new Button[q + 2, q + 2];//its q+2 because there are limits to the board so it wont go outside it
                    intarray = new int[q + 2, q + 2];
                    #region makeboard
                    for (int i = 0; i < b.GetLength(1); i++)//creates board
                    {
                        for (int j = 0; j < b.GetLength(0); j++)
                        {
                            b[i, j] = new Button();
                            b[i, j].Size = new Size(panel1.Width / (q + 2), panel1.Height / (q + 2));
                            b[i, j].Location = new Point(i * b[i, j].Width, j * b[i, j].Height);
                            panel1.Controls.Add(b[i, j]);
                            b[i, j].Click += Form1_Click;
                            b[i, j].BackColor = Color.White;
                            intarray[i, j] = 0;
                            int n = ((j * b.GetLength(1)) + i);
                            b[i, j].Tag = n.ToString();
                            if (i == 0 || i == q + 1 || j == 0 || j == q + 1)// limits are invisible
                            {
                                b[i, j].Visible = false;
                                b[i, j].Enabled = false;
                                b[i, j].BackColor = Color.Black;
                            }
                        }
                    }
                    b[b.GetLength(1) / 2, b.GetLength(0) / 2].BackColor = Color.Blue;//colors the beginning and the intarray beginning
                    intarray[b.GetLength(1) / 2, b.GetLength(0) / 2] = 1;
                    b[(b.GetLength(1) / 2) - 1, b.GetLength(0) / 2].BackColor = Color.Red;
                    intarray[(b.GetLength(1) / 2) - 1, b.GetLength(0) / 2] = 2;
                    b[b.GetLength(1) / 2, (b.GetLength(0) / 2) - 1].BackColor = Color.Red;
                    intarray[b.GetLength(1) / 2, (b.GetLength(0) / 2) - 1] = 2;
                    b[(b.GetLength(1) / 2) - 1, (b.GetLength(0) / 2) - 1].BackColor = Color.Blue;
                    intarray[(b.GetLength(1) / 2) - 1, (b.GetLength(0) / 2) - 1] = 1;
                    #endregion
                }
                else// an even number must be entered so that the begining can be in the middle
                {
                    MessageBox.Show("Please enter an even number");
                }
            }
        }
        void Form1_Click(object sender, EventArgs e)
        {
            #region definitions
            int ck = 0;//crimson counter
            int bk = 0;//blue counter
            int wk = 0;//white counter
            int howmanytot = 0;
            int howmany = 0;
            bool didithappen = false;
            string s = (((Button)(sender)).Tag).ToString();
            int n = int.Parse(s);
            int i = n % b.GetLength(1);
            int j = n / b.GetLength(1);
            int x = i;
            int y = j;
            int a = 0;
            int[] g = new int[2];
            int victory = 0;
            bool isnear = false;
            int v = -1, h = -1, d = 1;
            #endregion
            if (turn%2==0)
            {
                g = whatmovesaretherered(intarray);
            }
            
            if (g[0] == -1 && turn%2==0)
            {
                turn++;
                turnskipr++;
                if (turnskipb + turnskipr == 2)
                {
                    if (bk > ck)
                    {
                        
                        MessageBox.Show("blue wins");
                        pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                    if (bk < ck)
                    {
                       
                        MessageBox.Show("red wins");
                        pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                }
                else MessageBox.Show("A turn was skipped");//
                if (turn % 2 == 1)
                {
                    v = -1; h = -1; d = 1; a = 0; howmany = 0; howmanytot = 0; didithappen = false; isnear = false;
                    makemoveforai(v, h, d, a, howmany, howmanytot, didithappen, isnear);
                    turn++;
                }
            }
            else
            {
                if ((b[i, j].BackColor != Color.Red) && (b[i, j].BackColor != Color.Blue))//
                {
                    if (turn % 2 == 0)
                    {
                        turn++;
                        b[i, j].BackColor = Color.Red;

                        intarray[i, j] = 2;
                        #region move
                        for (; v < 2; v++, d++)
                        {
                            x = i; y = j;
                            if ((i + h != 0) && (i + h != b.GetLength(1) - 1) && (j + v != 0) && (j + v != b.GetLength(1) - 1) && (b[i + h, j + v].BackColor != b[i, j].BackColor) && (b[i + h, j + v].BackColor != Color.White))
                            {
                                isnear = true;
                                y = y + v;
                                x = x + h;
                                howmany = flipcopyboard(i, j, d, intarray);
                                while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                                {
                                    b[x, y].BackColor = b[i, j].BackColor;
                                    intarray[x, y] = intarray[i, j];
                                    y = y + v;
                                    x = x + h;
                                    a++;
                                    didithappen = true;
                                }
                                a = 0;
                            }
                            howmanytot = howmanytot + howmany;
                        }
                        //here
                        a = 0;
                        y = j;
                        x = i;
                        v--;
                        h++;
                        for (; h < 2; d++, h++)
                        {
                            x = i; y = j;
                            if (i + h != 0 && i + h != b.GetLength(1) - 1 && j + v != 0 && j + v != b.GetLength(1) - 1 && b[i + h, j + v].BackColor != b[i, j].BackColor && b[i + h, j + v].BackColor != Color.White)
                            {
                                isnear = true;
                                y = y + v;
                                x = x + h;
                                howmany = flipcopyboard(i, j, d, intarray);
                                while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                                {
                                    b[x, y].BackColor = b[i, j].BackColor; intarray[x, y] = intarray[i, j];
                                    y = y + v;
                                    x = x + h;
                                    a++; didithappen = true;
                                }
                                a = 0;
                            }
                            howmanytot = howmanytot + howmany;
                        }
                        a = 0;
                        y = j;
                        x = i;
                        h--;
                        v--;
                        for (; v > -2; d++, v--)
                        {
                            x = i; y = j;
                            if (i + h != 0 && i + h != b.GetLength(1) - 1 && j + v != 0 && j + v != b.GetLength(1) - 1 && b[i + h, j + v].BackColor != b[i, j].BackColor && b[i + h, j + v].BackColor != Color.White)
                            {
                                isnear = true;
                                y = y + v;
                                x = x + h;
                                howmany = flipcopyboard(i, j, d, intarray);
                                while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                                {
                                    b[x, y].BackColor = b[i, j].BackColor; intarray[x, y] = intarray[i, j];
                                    y = y + v;
                                    x = x + h;
                                    a++; didithappen = true;
                                }
                                a = 0;
                            }
                            howmanytot = howmanytot + howmany;
                        }
                        a = 0;
                        y = j;
                        x = i;
                        v++;
                        h--;
                        for (; h > -1; d++, h--)
                        {
                            x = i; y = j;
                            if (i + h != 0 && i + h != b.GetLength(1) - 1 && j + v != 0 && j + v != b.GetLength(1) - 1 && b[i + h, j + v].BackColor != b[i, j].BackColor && b[i + h, j + v].BackColor != Color.White)
                            {
                                isnear = true;
                                y = y + v;
                                x = x + h;
                                howmany = flipcopyboard(i, j, d, intarray);
                                while (y != 0 && x != 0 && y != b.GetLength(1) - 1 && x != b.GetLength(1) - 1 && a < howmany)
                                {
                                    b[x, y].BackColor = b[i, j].BackColor; intarray[x, y] = intarray[i, j];
                                    y = y + v;
                                    x = x + h;
                                    a++; didithappen = true;
                                }
                                a = 0;
                            }
                            howmanytot = howmanytot + howmany;
                        }

                        if (howmanytot == 0)
                        {
                            turn--;
                            b[i, j].BackColor = Color.White;
                            intarray[i, j] = 0;

                        }
                        #endregion
                    }
                }
            }
            if (turn % 2 == 1)
            {
                label1.Text = ("Blue's turn");
            }
            else
            {
                label1.Text = ("Red's turn");
            }
            ck = 0;
            bk = 0;
            wk = 0;
            for (int shura = 0; shura < b.GetLength(0); shura++)
            {
                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                {
                    if (b[shura, amuda].BackColor == Color.Red)
                    {
                        ck++;
                    }
                    if (b[shura, amuda].BackColor == Color.Blue)
                    {
                        bk++;

                    }
                    if (b[shura, amuda].BackColor == Color.White)
                    {
                        wk++;

                    }
                    label2.Text = ("red: " + ck);
                    label3.Text = ("blue: " + bk);
                }
            }
            if (ck == 0)
            {
                MessageBox.Show("blue wins");
                pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            if (bk == 0)
            {
                MessageBox.Show("red wins");
                pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            if (wk == 0 && bk > ck)
            {
                MessageBox.Show("blue wins");
                pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            if (wk == 0 && bk < ck)
            {
                MessageBox.Show("red wins");
                pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            turnskipr = 0;
            turnskipb = 0;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)//nothing
        {
        }
        private void Form1_Load(object sender, EventArgs e)//nothing
        {
        }
        private void panel1_Paint(object sender, PaintEventArgs e)//nothing
        {
        }
        private void label1_Click(object sender, EventArgs e)//nothing
        {
        }
        private void button2_Click(object sender, EventArgs e)//hint
        {
            int[] retarray = whatmovesaretherered(intarray);
            if (retarray[0] == -1)
            {
                MessageBox.Show("There are no possible moves. please click on of the tiles for a turn to be skipped");
            }
            else
            { b[retarray[0], retarray[1]].BackColor = Color.LightGray; }//the suggested coordinates
        }
        private void button3_Click(object sender, EventArgs e)//new game
        {
            clearararay();
            pictureBox1.Visible = false;
        }
        private void button4_Click(object sender, EventArgs e)//cpu plays
        {
            if (turn % 2 == 1)
            {
                int v = -1, h = -1, d = 1, a = 0, howmany = 0, howmanytot = 0; bool didithappen = false, isnear = false;//declares all ints
                makemoveforai(v, h, d, a, howmany, howmanytot, didithappen, isnear);//does move
                turn++;//ups turn
                ck = 0;
                bk = 0;
                int wk = 0;
                if (turn % 2 == 1)
                {
                    label1.Text = ("Blue's turn");
                }
                else
                {
                    label1.Text = ("Red's turn");
                }
                for (int shura = 0; shura < b.GetLength(0); shura++)
                {
                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                    {
                        if (b[shura, amuda].BackColor == Color.Red)
                        {
                            ck++;
                        }
                        if (b[shura, amuda].BackColor == Color.Blue)
                        {
                            bk++;

                        }
                        if (b[shura, amuda].BackColor == Color.White)
                        {
                            wk++;

                        }
                        label2.Text = ("red: " + ck);
                        label3.Text = ("blue: " + bk);//counts them all
                    }
                }
                if (ck == 0)//win check that also shows pandas
                {
                    MessageBox.Show("blue wins");
                    pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                if (bk == 0)
                {
                    MessageBox.Show("red wins");
                    pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                if (wk == 0 && bk > ck)
                {
                    MessageBox.Show("blue wins");
                    pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                if (wk == 0 && bk < ck)
                {
                    MessageBox.Show("red wins");
                    pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                }
            }
        }
    }
}