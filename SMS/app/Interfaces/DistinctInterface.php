<?php

namespace App\Interfaces;

interface DistinctInterface
{
    public function all();
    public function find($id);
    public function create(array $data);
    public function getByRegion($region_id);
    public function update($id, array $data);
    public function delete($id);
}