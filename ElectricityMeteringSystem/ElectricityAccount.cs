namespace ElectricityMeteringSystem;

public class ElectricityAccount
{
    protected decimal _balance;
    protected bool _isActive;
    protected decimal _baseTariff;
    
    public ElectricityAccount(decimal balance, decimal baseTariff)
    {
        _balance = balance;
        _baseTariff = baseTariff;
        _isActive = true;
    }

    public decimal Balance
    {
        get => _balance;
    }
    
    public bool IsActive
    {
        get => _isActive;
    }

    public virtual void Consume(int kwh, bool isNight)
    {
        if (!_isActive)
        {
            return;
        }
        else
        {
            _balance -= kwh * _baseTariff;
            if (_balance < 0)
            {
                _isActive = false;
            }
        }
    }

    public bool Pay(decimal amount)
    {
        if(amount <= 0)
        {
            _balance += amount;
            return false;
        }
        else
        {
            if (_balance >= 0)
            {
                return true;
            }
        }
        return false;
    }
    
    
}