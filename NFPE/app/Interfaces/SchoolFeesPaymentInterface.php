<?php

namespace App\Interfaces;

interface SchoolFeesPaymentInterface
{
    public function all();
    public function find($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function getByStudent($studentId);
    public function getAllPayments($current_school_session_id, $class_id, $month, $all);
}
