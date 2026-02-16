namespace ElectricityMeteringSystem;

public class CommercialAccount:ElectricityAccount
{
    private bool _dayTariff;
    private bool _nightTariff;
    private decimal _preferentialLimit;
    private decimal _penaltyRate;
    private decimal _monthlyConsumption;

    public CommercialAccount(decimal balance, decimal baseTariff, bool dayTariff, bool nightTariff, decimal preferentialLimit) : base(balance, baseTariff)
    {
        _dayTariff = dayTariff;
        _nightTariff = nightTariff;
        _preferentialLimit = preferentialLimit;
    }
    public override void Consume(int kwh, bool isNight)
    {
        if (!_isActive)
        {
            return;
        }

        if (kwh <= 0)
        {
            return;
        }

        if (isNight == true && _nightTariff && _dayTariff)
        {
            _balance -= kwh * _preferentialLimit;
        }
        _penaltyRate = kwh * _monthlyConsumption;
        _balance -= _penaltyRate;
        if (_balance < 0)
        {
            _isActive = false;
            const decimal penalty = 1000;
            _balance -= penalty;
            return;
        }
    }

    public void ResetMonth()
    {
        _monthlyConsumption = 0;
    }
}