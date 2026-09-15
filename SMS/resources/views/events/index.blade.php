@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2 mx-auto">
                    <div class="col ">
                        <p class="display-6 my-2 fw-bold" style="font-size: 20px"><i class="bi bi-calendar-event"></i>
                            @lang('localizationkeys.CreateEvent')</p>
                        <div class="row bg-white p-4 shadow-sm">
                            @include('components.events.event-calendar', ['editable' => 'true', 'selectable' => 'true'])
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection