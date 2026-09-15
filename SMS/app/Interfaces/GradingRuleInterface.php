<?php

namespace App\Interfaces;

interface GradingRuleInterface {
    public function create(array $data);

    public function getAll($session_id, $filters = []);

    public function findById($id);

    public function update($id, array $data);

    public function delete($id);
}