using System;
using System.Collections.Generic;
using System.Text;

namespace AtmMachine;


public delegate void WithdrawMoney();


public class User
{

    public event WithdrawMoney ifOpted;
    public event WithdrawMoney IfNotOpted;
    public int AccountNo { get; set; }
    public int balance { get; set; }
    public bool optService { get; set; }

    public User(int accno, int bal, bool opt)
    {
        AccountNo = accno;
        balance = bal;
        optService = opt;
    }

    public void withdrawMoney()
    {

        if (optService)
        {
            if (ifOpted != null)
            {
                ifOpted();

            }

        }
        else
        {
            if (IfNotOpted != null)
            {
                IfNotOpted();
            }
        }


    }

}