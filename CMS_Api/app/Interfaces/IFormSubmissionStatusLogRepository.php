<?php

namespace App\Interfaces;

interface IFormSubmissionStatusLogRepository
{
    public function create(array $data);
    public function index();
}