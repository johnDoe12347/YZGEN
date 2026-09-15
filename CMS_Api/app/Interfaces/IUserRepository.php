<?php

namespace App\Interfaces;

interface IUserRepository{
    public function getAll();
    public function getById($id);
    public function delete($id);
    public function create(array $data);
    public function update($id, array $data);
    public function verifyOtp(array $data);
    public function setNewPassword(array $data);
    public function sign(array $data);
    public function getUserByEmail(array $data);
    public function resetPassword(array $data);
    public function dropdownUser();
   
}
