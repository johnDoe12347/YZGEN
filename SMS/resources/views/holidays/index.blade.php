@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            {{-- Left Sidebar --}}
            @include('layouts.left-menu')

            {{-- Main Content --}}
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    @php
                        $role = Auth::user()->role;
                        $userRole = \App\Models\Role::where('name', $role)->first();
                    @endphp
                    <div class="col ">
                        <p class="display-6 my-3 fw-bold" style="font-size: 20px">
                            <i class="bi bi-megaphone pe-2"></i>@lang('localizationkeys.HolidayList')
                        </p>
                        
                        @if (session()->has('success'))
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                {{ session('success') }}
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        @endif
                        @if(auth()->user()->role == 'Admin')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="d-flex justify-content-end align-items-center mb-3">
                                <a href="{{ route('holidays.generate_sat_sun_holiday') }}" class="btn btn-outline-primary px-4 me-2">
                                    <i class="fa-solid fa-plus"></i> @lang('localizationkeys.GenerateSatSunHolidays')
                                </a>
                                <a href="{{ route('holidays.create') }}" class="btn btn-outline-primary px-4">
                                    <i class="fa-solid fa-plus"></i> @lang('localizationkeys.CreateHoliday')
                                </a>
                        </div>
                        @endif
                       @if($holidays->count() > 0)
                            <div class="table-responsive border rounded">
                                <table class="table table-bordered">
                                    <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.Name')</th>
                                            <th>@lang('localizationkeys.HolidayDate')</th>
                                            <th>@lang('localizationkeys.Note')</th>
                                            @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                                            <th>@lang('localizationkeys.IsShowOnNotice')</th>
                                            <th>@lang('localizationkeys.Actions')</th>
                                            @endif
                                        </tr>
                                    </thead>
                                    <tbody class="bg-white-10">
                                        @foreach ($holidays as $index => $holiday)
                                            <tr>
                                                <td>{{ $holidays->firstItem() + $index }}</td>
                                                <td>{{ $holiday->name }}</td>
                                                <td>{{ $holiday->holiday_date }}</td>
                                                <td>{{ strip_tags($holiday->note) }}</td>
                                                @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                                                <td>
                                                    <span class="{{ $holiday->is_show_on_notice ? 'text-success' : 'text-muted' }}">
                                                        {{ $holiday->is_show_on_notice ? 'Yes' : 'No' }}
                                                    </span>
                                                </td>
                                                <td>
                                                    <a href="{{ route('holidays.edit', $holiday->id) }}"
                                                    class="btn btn-outline-primary btn-sm">@lang('localizationkeys.Edit')</a>

                                                    <form action="{{ route('holidays.destroy', $holiday->id) }}" method="POST"
                                                        style="display:inline-block;"
                                                        onsubmit="return confirm('Are you sure you want to delete this holiday?');">
                                                        @csrf
                                                        @method('DELETE')
                                                        <button type="submit" class="btn btn-outline-danger btn-sm">@lang('localizationkeys.Delete')</button>
                                                    </form>
                                                </td>
                                                @endif
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                                    {{$holidays->links()}}
                                </div>
                            @else
                                <p>@lang('localizationkeys.NoDataFound')</p>
                            @endif
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    </div>
@endsection