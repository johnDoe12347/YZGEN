<?php

namespace App\Interfaces;

interface TeacherFeesPaymentInterface
{
    public function store(array $data);
    public function getAll();
    public function getAllPaidTeacher($month);
    public function findById($id);
    public function update(array $data, $id);
    public function delete($id);
    public function getByTeacherId($teacherId, $month);
}
