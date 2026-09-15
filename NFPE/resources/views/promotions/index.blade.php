@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-lg-10">
                <div class="row pt-3">
                    <div class="col ps-4">
                        <p class="display-6 mb-3 mt-2 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.PromotionLevels')
                        </p>
                        @include('session-messages')
                        <div class="bg-white-10 px-3">
                            <table class="table mt-4 ">
                                <thead>
                                    <tr>
                                        <th>@lang('localizationkeys.Level')</th>
                                        <th>@lang('localizationkeys.TotalStudents')</th>
                                        <th>@lang('localizationkeys.PromotionStatus')</th>
                                        <th>@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @foreach($levels as $level)
                                        <tr>
                                            <td>{{ $level['name'] }}</td>
                                            <td>{{ $level['count'] }}</td>
                                            <td>
                                                @if($level['promoted'])
                                                    <span class="badge bg-success">
                                                        @lang('localizationkeys.Promoted')
                                                    </span>
                                                @else
                                                    <span class="badge bg-danger">
                                                        @lang('localizationkeys.NotPromoted')
                                                    </span>
                                                @endif
                                            </td>
                                            <td>
                                                @if($level['promoted'])
                                                    No action needed
                                                @else
                                                    <a href="{{ route('promotions.create', ['level' => $level['name']]) }}"
                                                        class="btn btn-sm btn-outline-primary">
                                                        <i class="bi bi-sort-numeric-up-alt"></i>
                                                        @lang('localizationkeys.Promote')
                                                    </a>
                                                @endif
                                            </td>
                                        </tr>
                                    @endforeach
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection