<?php

namespace App\Interfaces;

interface HolidayInterface {
    public function create(array $data);

    public function getAll($session_id);
}