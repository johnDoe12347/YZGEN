<?php

namespace App\Interfaces;

interface LeaveRequestInterface
{
    public function paginate($perPage = 10, $user = null, $request = null);

    public function create(array $data);

    public function findById($id);

    public function update($id, array $data);

    public function delete($id);
}