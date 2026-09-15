<?php

namespace App\Interfaces;

interface ITagRepository
{
    public function searchByTag($keyword);
    public function store(array $data);
    public function getByPostId($post_id);
    public function update($id,array $data);
    public function deleteByPostId($post_id);
}