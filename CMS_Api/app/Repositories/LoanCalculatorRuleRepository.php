<?php

namespace App\Repositories;
use App\Interfaces\ILoanCalculatorRuleRepository;
use App\Models\LoanCalculatorRuleModel;

class LoanCalculatorRuleRepository implements ILoanCalculatorRuleRepository
{
    public function getAll()
    {
        return LoanCalculatorRuleModel::where('is_delete',0)->get();
    }

    public function getById($id)
    {
        return LoanCalculatorRuleModel::where('is_delete',0)->find($id);
    }

    public function create(array $data)
    {
        return LoanCalculatorRuleModel::create($data)->fresh();
    }

    public function update($id,array $data)
    {
        $loancalulaterule =$this->getById($id);

        if($loancalulaterule){
            $loancalulaterule->update($data);
            return $loancalulaterule;
        }
        return null;
    }

    public function delete($id)
    {
        $loancalulaterule = $this->getById($id);
        if($loancalulaterule){
            $loancalulaterule->is_delete=1;
            $loancalulaterule->deleted_at =now();
            $loancalulaterule->save();
        }
        return false;
    }

    public function getByLng($lng)
    {
        return LoanCalculatorRuleModel::where('is_delete', 0)->get();
    }
}