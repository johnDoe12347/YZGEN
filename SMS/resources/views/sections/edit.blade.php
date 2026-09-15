@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <p class="display-6 mb-3 fw-bold" style="font-size: 20px; mt-2"> Edit
                            Section</p>
                        @include('session-messages')
                        <div class="row">
                            <form class="col-6 bg-white-10 p-4" style="border-radius: 10px"
                                action="{{route('section.update')}}" method="POST">
                                @csrf
                                <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                <input type="hidden" name="section_id" value="{{$section_id}}">
                                <div class="mb-3">
                                    <label for="section_name" class="form-label">Section Name</label>
                                    <input class="form-control" id="section_name" name="section_name" type="text"
                                        value="{{$section->section_name}}">
                                </div>
                                <div class="mb-3">
                                    <label for="room_no" class="form-label">Room number</label>
                                    <input class="form-control" id="room_no" name="room_no" type="text"
                                        value="{{$section->room_no}}">
                                </div>
                                <button type="submit" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                    Save</button>
                            </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection